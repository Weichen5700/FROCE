using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging.Abstractions;
using RoceTool.Core;
using RoceTool.Web;

namespace RoceTool.Tests;

public sealed class BankResearchTests
{
    private static readonly string[] RankedCodes = ["004", "822", "006", "013", "007", "017", "012", "808"];

    [Fact]
    public void PackagedRankingCoversEightBanksBySameDateAssetsIncludingUnlistedBank()
    {
        var operating = BankResearchStore.Parse(Read("bank-operating-data.json"), requireRanking: true);
        Assert.Equal(new DateOnly(2025, 12, 31), operating.RankingDate);
        Assert.Equal(RankedCodes, operating.Banks.OrderBy(x => x.AssetRank).Select(x => x.BankCode));
        Assert.Equal(Enumerable.Range(1, 8), operating.Banks.Select(x => x.AssetRank));
        Assert.Equal(operating.Banks.Select(x => x.RankAssetsMillion).OrderDescending(),
            operating.Banks.Select(x => x.RankAssetsMillion));
        Assert.All(operating.Banks, bank => Assert.Equal(bank.RankAssetsMillion,
            bank.Observations.Single(x => x.MetricId == "total-assets" && x.Period == "2025FY").Value));
        Assert.Null(operating.Banks.Single(x => x.BankCode == "004").StockNo);
        Assert.All(operating.Banks.Where(x => x.BankCode != "004"), bank =>
        {
            Assert.NotNull(bank.StockNo);
            Assert.False(string.IsNullOrWhiteSpace(bank.StockName));
        });
        Assert.Contains("非合併", operating.RankingBasis);
    }

    [Fact]
    public void PackagedOperatingAndCapitalDataKeepDistinctCoverageAndSubjects()
    {
        var store = Store();
        Assert.Null(store.Error);
        Assert.Null(store.CapitalError);
        Assert.Equal(8, store.Banks.Count);
        Assert.Equal(408, store.Banks.Sum(x => x.Bank.Observations.Count));
        Assert.Equal(112, store.Banks.Sum(x => x.CapitalObservations.Count));
        foreach (var profile in store.Banks)
        {
            Assert.Equal(new[] { "2023FY", "2024FY", "2025FY" },
                profile.Bank.Observations.Select(x => x.Period).Distinct().Order());
            Assert.Equal(new[] { "2024FY", "2025FY" },
                profile.CapitalObservations.Select(x => x.Period).Distinct().Order());
            Assert.Equal(51, profile.Bank.Observations.Count);
            Assert.Equal(14, profile.CapitalObservations.Count);
            Assert.All(profile.AllObservations, item =>
            {
                Assert.Equal(profile.Bank.Name, item.Entity);
                Assert.NotNull(item.Value);
                Assert.False(string.IsNullOrWhiteSpace(item.SourcePage));
                Assert.StartsWith("https://", item.SourceUrl);
            });
        }
    }

    [Fact]
    public void AllEightBanksHaveThreeComparable2025AnalysisCards()
    {
        foreach (var profile in Store().Banks)
        {
            var cards = BankAnalysisCalculator.BuildCards(profile, 2025);
            Assert.Equal(new[] { "bank-operating", "bank-quality", "bank-capital" }, cards.Select(x => x.Id));
            Assert.All(cards, card =>
            {
                Assert.NotEmpty(card.Question);
                Assert.NotEmpty(card.NextQuestions);
                Assert.NotEmpty(card.Comparisons);
                Assert.All(card.Comparisons, comparison =>
                {
                    Assert.Equal(FinanceComparisonStatus.Comparable, comparison.Status);
                    Assert.Equal(2024, comparison.PreviousYear);
                    Assert.Equal(2025, comparison.CurrentYear);
                    Assert.Equal(profile.Bank.Name, comparison.PreviousObservation!.Entity);
                    Assert.Equal(profile.Bank.Name, comparison.CurrentObservation!.Entity);
                });
            });
        }
    }

    [Fact]
    public void AllEightCapitalBridgesReconcileWithoutMixingOperatingRatios()
    {
        foreach (var profile in Store().Banks)
        {
            var capital = BankAnalysisCalculator.Compare(profile.CapitalObservations, "cet1-capital", profile.Bank.Name, 2025);
            var rwa = BankAnalysisCalculator.Compare(profile.CapitalObservations, "rwa", profile.Bank.Name, 2025);
            var bridge = BankAnalysisCalculator.CapitalBridge(capital, rwa);
            Assert.True(bridge.Available, $"{profile.Bank.Name}: {bridge.Message}");
            Assert.Equal(capital.PreviousObservation!.Value!.Value / rwa.PreviousObservation!.Value!.Value * 100m,
                bridge.PreviousRatio);
            Assert.Equal(capital.CurrentObservation!.Value!.Value / rwa.CurrentObservation!.Value!.Value * 100m,
                bridge.CurrentRatio);
            Assert.Equal(bridge.CurrentRatio - bridge.PreviousRatio, bridge.TotalChangePoints);
            Assert.InRange(Math.Abs(bridge.CapitalEffectPoints!.Value + bridge.RwaEffectPoints!.Value - bridge.TotalChangePoints!.Value),
                0m, 0.000000000000000001m);
            Assert.Contains("算術拆解", bridge.Message);
        }
    }

    [Fact]
    public void CapitalAmountsReproduceDisclosedRatiosWithinTwoDecimalRounding()
    {
        foreach (var profile in Store().Banks)
        foreach (var year in new[] { 2024, 2025 })
        {
            var items = profile.CapitalObservations.Where(x => x.Period == $"{year}FY").ToArray();
            var rwa = items.Single(x => x.MetricId == "rwa").Value!.Value;
            Assert.True(rwa > 0m);
            foreach (var (amountId, ratioId) in new[]
            {
                ("cet1-capital", "cet1-ratio"), ("tier1-capital", "tier1-ratio"), ("total-capital", "car")
            })
            {
                var amount = items.Single(x => x.MetricId == amountId).Value!.Value;
                var disclosed = items.Single(x => x.MetricId == ratioId).Value!.Value;
                Assert.InRange(Math.Abs(amount / rwa * 100m - disclosed), 0m, 0.005m);
            }
        }
    }

    [Theory]
    [InlineData("entity", "另一家銀行")]
    [InlineData("category", "capital")]
    [InlineData("period", "2023H1")]
    [InlineData("asOfDate", "2023-06-30")]
    [InlineData("dateBasis", "sourceDate")]
    [InlineData("sourceUrl", "javascript:alert(1)")]
    [InlineData("sourceUrl", "https://user:password@example.com/report.pdf")]
    [InlineData("unit", "%")]
    [InlineData("periodType", "annual")]
    [InlineData("sourceVersion", "")]
    [InlineData("metricId", "not-an-allowed-metric")]
    public void OperatingContractRejectsUntraceableOrMismatchedObservation(string field, string value)
    {
        var json = OperatingJson();
        json["banks"]![0]!["observations"]![0]![field] = value;
        Assert.Throws<InvalidDataException>(() => BankResearchStore.Parse(json.ToJsonString(), requireRanking: true));
    }

    [Theory]
    [InlineData("source")]
    [InlineData("basis")]
    [InlineData("date")]
    [InlineData("missingBank")]
    [InlineData("duplicateRank")]
    [InlineData("duplicateCode")]
    [InlineData("wrongAssetsOrder")]
    public void RankingContractRejectsMissingSourceOrInvalidEightBankRanking(string invalidField)
    {
        var json = OperatingJson();
        switch (invalidField)
        {
            case "source": json["rankingSource"]!["url"] = "http://example.com/report.pdf"; break;
            case "basis": json["rankingBasis"] = ""; break;
            case "date": json["rankingDate"] = "2099-12-31"; break;
            case "missingBank": json["banks"]!.AsArray().RemoveAt(7); break;
            case "duplicateRank": json["banks"]![1]!["assetRank"] = 1; break;
            case "duplicateCode": json["banks"]![1]!["bankCode"] = "004"; break;
            case "wrongAssetsOrder": json["banks"]![1]!["rankAssetsMillion"] = 99999999m; break;
        }
        Assert.Throws<InvalidDataException>(() => BankResearchStore.Parse(json.ToJsonString(), requireRanking: true));
    }

    [Fact]
    public void MissingCapitalFilePreservesAllOperatingResearchWithVisibleDiagnostic()
    {
        WithTemporaryDirectory(directory =>
        {
            File.WriteAllText(Path.Combine(directory, "bank-operating-data.json"), Read("bank-operating-data.json"));
            var store = new BankResearchStore(directory, NullLogger<BankResearchStore>.Instance);
            Assert.Null(store.Error);
            Assert.NotNull(store.CapitalError);
            Assert.Equal(8, store.Banks.Count);
            Assert.Equal(408, store.Banks.Sum(x => x.Bank.Observations.Count));
            Assert.All(store.Banks, profile => Assert.Empty(profile.CapitalObservations));
            Assert.All(store.Banks, profile => Assert.False(BankAnalysisCalculator.CapitalBridge(
                BankAnalysisCalculator.Compare(profile.CapitalObservations, "cet1-capital", profile.Bank.Name, 2025),
                BankAnalysisCalculator.Compare(profile.CapitalObservations, "rwa", profile.Bank.Name, 2025)).Available));
        });
    }

    [Fact]
    public void CapitalBankCodeCannotAttachDifferentBankIdentityToOperatingProfile()
    {
        var capital = JsonNode.Parse(Read("bank-capital-data.json"))!.AsObject();
        capital["banks"]![0]!["name"] = "中國信託商業銀行";
        foreach (var item in capital["banks"]![0]!["observations"]!.AsArray()) item!["entity"] = "中國信託商業銀行";
        WithTemporaryDirectory(directory =>
        {
            File.WriteAllText(Path.Combine(directory, "bank-operating-data.json"), Read("bank-operating-data.json"));
            File.WriteAllText(Path.Combine(directory, "bank-capital-data.json"), capital.ToJsonString());
            var store = new BankResearchStore(directory, NullLogger<BankResearchStore>.Instance);
            Assert.Null(store.Error);
            Assert.NotNull(store.CapitalError);
            Assert.Equal(8, store.Banks.Count);
            Assert.All(store.Banks, profile => Assert.Empty(profile.CapitalObservations));
        });
    }

    [Fact]
    public void CapitalBridgeRejectsMismatchedYearPairsEvenWhenTheSameSourceContainsAllThreeYears()
    {
        var observations = new[]
        {
            Observation("cet1-capital", 2024, 100m), Observation("cet1-capital", 2025, 120m),
            Observation("rwa", 2023, 800m), Observation("rwa", 2024, 900m)
        };
        var capital = BankAnalysisCalculator.Compare(observations, "cet1-capital", "測試銀行", 2025);
        var rwa = BankAnalysisCalculator.Compare(observations, "rwa", "測試銀行", 2024);
        Assert.True(capital.HasComparableChange);
        Assert.True(rwa.HasComparableChange);
        var result = BankAnalysisCalculator.CapitalBridge(capital, rwa);
        Assert.False(result.Available);
        Assert.Null(result.TotalChangePoints);
    }

    [Fact]
    public void HistoricalNameOutsideSelectedYearsDoesNotOverrideCurrentComparisonIdentity()
    {
        var historical = Observation("loans", 2023, 90m);
        historical.Metric = "舊的放款名稱";
        historical.Entity = "舊銀行名稱";
        var result = BankAnalysisCalculator.Compare(
            [historical, Observation("loans", 2024, 100m), Observation("loans", 2025, 120m)], "loans", "測試銀行", 2025);
        Assert.Equal(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Equal(20m, result.GrowthPercent);
        Assert.Equal("測試銀行", result.Definition.Entity);
        Assert.Equal("放款總額", result.Definition.Metric);
        Assert.DoesNotContain(result.PreviousObservations.Concat(result.CurrentObservations), item => item.Period == "2023FY");
    }

    private static BankResearchStore Store() => new(NullLogger<BankResearchStore>.Instance);
    private static string Read(string file) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "BankResearchData", file));
    private static JsonObject OperatingJson() => JsonNode.Parse(Read("bank-operating-data.json"))!.AsObject();

    private static FinanceResearchObservation Observation(string metricId, int year, decimal value)
    {
        var metric = BankAnalysisCalculator.Metrics[metricId];
        return new()
        {
            MetricId = metricId, Metric = metric.Name, Category = metric.Category, PeriodType = metric.PeriodType,
            Period = $"{year}FY", Value = value, Unit = metric.Unit, Entity = "測試銀行",
            Basis = "銀行本行期末資料", AccountingRegime = "同監理口徑", Meaning = "測試歷史變化",
            SourceName = "同一份三年比較資料", SourceUrl = "https://example.com/three-years.pdf", SourcePage = "第 1 頁",
            SourceVersion = "同一版本", AsOfDate = new DateOnly(year, 12, 31), DateBasis = "periodEnd"
        };
    }

    private static void WithTemporaryDirectory(Action<string> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), $"roce-bank-research-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        try { action(directory); }
        finally
        {
            // Only these two named files can be created by this helper; no recursive deletion.
            foreach (var name in new[] { "bank-operating-data.json", "bank-capital-data.json" })
            {
                var file = Path.Combine(directory, name);
                if (File.Exists(file)) File.Delete(file);
            }
            Directory.Delete(directory);
        }
    }
}
