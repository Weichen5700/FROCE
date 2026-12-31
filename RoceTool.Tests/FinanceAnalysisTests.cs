using System.Text.Json;
using RoceTool.Core;

namespace RoceTool.Tests;

public sealed class FinanceAnalysisTests
{
    [Fact]
    public void AmountGrowthRetainsBothSourcesAndUnroundedValues()
    {
        var previous = Observation(2024, 77966m);
        var current = Observation(2025, 94782m);
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, current], 2025);

        Assert.Equal(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Equal(16816m, result.Difference);
        Assert.Equal(16816m / 77966m * 100m, result.GrowthPercent);
        Assert.Null(result.PercentagePointChange);
        Assert.Same(previous, result.PreviousObservation);
        Assert.Same(current, result.CurrentObservation);
        Assert.Equal("+21.57%", result.ChangeDisplay);
    }

    [Fact]
    public void RatioChangeUsesPercentagePointsAndBasisPointsInsteadOfRelativeGrowth()
    {
        var previous = Observation(2024, 13.89m, "%");
        var current = Observation(2025, 14.58m, "%");
        var result = FinanceAnalysisCalculator.Compare(Ratio(), [previous, current], 2025);

        Assert.Equal(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Equal(0.69m, result.PercentagePointChange);
        Assert.Equal(69m, result.BasisPointChange);
        Assert.Null(result.GrowthPercent);
        Assert.Equal("+0.69 個百分點（+69 bp）", result.ChangeDisplay);
    }

    [Fact]
    public void RatioZeroIsAValueWhileUnknownIsNotReplacedByZero()
    {
        var zero = FinanceAnalysisCalculator.Compare(Ratio(), [Observation(2024, 0m, "%"), Observation(2025, 0.15m, "%")], 2025);
        Assert.Equal(FinanceComparisonStatus.Comparable, zero.Status);
        Assert.Equal(0.15m, zero.PercentagePointChange);

        var missing = FinanceAnalysisCalculator.Compare(Ratio(), [Observation(2024, null, "%"), Observation(2025, 0.15m, "%")], 2025);
        Assert.Equal(FinanceComparisonStatus.MissingValue, missing.Status);
        Assert.Null(missing.Difference);
        Assert.Null(missing.PreviousObservation!.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void AmountWithNonPositiveBaseShowsDifferenceWithoutOrdinaryGrowth(int before)
    {
        var result = FinanceAnalysisCalculator.Compare(Amount(), [Observation(2024, before), Observation(2025, 20m)], 2025);
        Assert.Equal(FinanceComparisonStatus.NonPositiveBase, result.Status);
        Assert.Equal(20m - before, result.Difference);
        Assert.Null(result.GrowthPercent);
        Assert.False(result.HasComparableChange);
    }

    [Fact]
    public void MissingPeriodAndWrongEntityAreNotSubstitutedFromOtherObservations()
    {
        var otherBank = Observation(2024, 100m);
        otherBank.Entity = "其他銀行";
        var result = FinanceAnalysisCalculator.Compare(Amount(), [otherBank, Observation(2025, 120m)], 2025);
        Assert.Equal(FinanceComparisonStatus.MissingObservation, result.Status);
        Assert.Empty(result.PreviousObservations);
        Assert.Contains("2024FY", result.Message);
        Assert.Null(result.Difference);
    }

    [Fact]
    public void DuplicatePeriodsRequireExplicitResolutionEvenIfValuesMatch()
    {
        var previous = Observation(2024, 100m);
        var otherVersion = Observation(2024, 100m);
        otherVersion.SourceVersion = "另一個版本";
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, otherVersion, Observation(2025, 120m)], 2025);
        Assert.Equal(FinanceComparisonStatus.AmbiguousObservations, result.Status);
        Assert.Equal(2, result.PreviousObservations.Count);
        Assert.Null(result.PreviousObservation);
        Assert.Null(result.GrowthPercent);
    }

    [Theory]
    [InlineData("unit")]
    [InlineData("basis")]
    [InlineData("regime")]
    [InlineData("version")]
    public void IncompatibleMetadataStopsCalculation(string field)
    {
        var current = Observation(2025, 120m);
        ChangeMetadata(current, field);
        var result = FinanceAnalysisCalculator.Compare(Amount(), [Observation(2024, 100m), current], 2025);
        Assert.Equal(FinanceComparisonStatus.IncompatibleMetadata, result.Status);
        Assert.Null(result.Difference);
        Assert.Equal(120m, result.CurrentObservation!.Value);
    }

    [Fact]
    public void ExplicitMatchingComparisonSeriesAllowsReviewedVersionsToDiffer()
    {
        var previous = Observation(2024, 100m);
        var current = Observation(2025, 120m);
        current.SourceVersion = "新的原期報表";
        previous.ComparisonSeries = current.ComparisonSeries = "經人工核對的同口徑年度序列";
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, current], 2025);
        Assert.Equal(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Equal(20m, result.GrowthPercent);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("同口徑序列", "")]
    [InlineData("", "同口徑序列")]
    [InlineData("前序列", "後序列")]
    public void AbsentOneSidedOrDifferentSeriesCannotBypassVersionMismatch(string previousSeries, string currentSeries)
    {
        var previous = Observation(2024, 100m);
        var current = Observation(2025, 120m);
        previous.ComparisonSeries = previousSeries;
        current.ComparisonSeries = currentSeries;
        current.SourceVersion = "另一個版本";
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, current], 2025);
        Assert.Equal(FinanceComparisonStatus.IncompatibleMetadata, result.Status);
        Assert.Null(result.GrowthPercent);
    }

    [Theory]
    [InlineData("unit")]
    [InlineData("basis")]
    [InlineData("regime")]
    public void ReviewedSeriesCannotBypassUnitScopeOrRegime(string field)
    {
        var previous = Observation(2024, 100m);
        var current = Observation(2025, 120m);
        previous.ComparisonSeries = current.ComparisonSeries = "經人工核對的序列";
        current.SourceVersion = "另一個版本";
        ChangeMetadata(current, field);
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, current], 2025);
        Assert.Equal(FinanceComparisonStatus.IncompatibleMetadata, result.Status);
        Assert.Null(result.GrowthPercent);
    }

    [Theory]
    [InlineData("2025H1", "2025-06-30")]
    [InlineData("2025FY", "2025-06-30")]
    public void HalfYearIsNotTreatedAsAnnual(string period, string endDate)
    {
        var current = Observation(2025, 120m);
        current.Period = period;
        current.AsOfDate = DateOnly.Parse(endDate);
        var result = FinanceAnalysisCalculator.Compare(Amount(), [Observation(2024, 100m), current], 2025);
        Assert.NotEqual(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Null(result.GrowthPercent);
    }

    [Theory]
    [InlineData("quarter")]
    [InlineData("yearToDate")]
    [InlineData("periodEnd")]
    public void ExplicitMeasurementPeriodCannotBeMixedWithAnnualEvenUnderFyStorageLabel(string currentPeriodType)
    {
        var previous = Observation(2024, 100m);
        previous.PeriodType = "annual";
        var current = Observation(2025, 120m);
        current.PeriodType = currentPeriodType;
        var result = FinanceAnalysisCalculator.Compare(Amount(), [previous, current], 2025);
        Assert.Equal(FinanceComparisonStatus.IncompatibleMetadata, result.Status);
        Assert.Contains("量測期間", result.Message);
        Assert.Null(result.GrowthPercent);
    }

    [Fact]
    public void ExplicitPeriodEndIsAcceptedForYearEndBalances()
    {
        var previous = Observation(2024, 100m);
        var current = Observation(2025, 120m);
        previous.PeriodType = current.PeriodType = "periodEnd";
        var definition = Amount() with { PeriodType = FinanceMeasurementPeriod.YearEnd };
        var result = FinanceAnalysisCalculator.Compare(definition, [previous, current], 2025);
        Assert.Equal(FinanceComparisonStatus.Comparable, result.Status);
        Assert.Equal("年底", result.PeriodTypeLabel);
    }

    [Theory]
    [InlineData("source")]
    [InlineData("dateBasis")]
    [InlineData("emptyBasis")]
    public void InvalidTraceabilityOrDateMetadataFailsClosed(string invalidField)
    {
        var current = Observation(2025, 120m);
        if (invalidField == "source") current.SourceUrl = "javascript:alert(1)";
        if (invalidField == "dateBasis") current.DateBasis = "sourceDate";
        if (invalidField == "emptyBasis") current.Basis = "";
        var result = FinanceAnalysisCalculator.Compare(Amount(), [Observation(2024, 100m), current], 2025);
        Assert.Equal(FinanceComparisonStatus.InvalidMetadata, result.Status);
        Assert.Null(result.Difference);
    }

    [Fact]
    public void DifferenceAndGrowthOverflowsProduceExplicitMissingResults()
    {
        var differenceOverflow = FinanceAnalysisCalculator.Compare(Amount(),
            [Observation(2024, decimal.MinValue), Observation(2025, decimal.MaxValue)], 2025);
        var growthOverflow = FinanceAnalysisCalculator.Compare(Amount(),
            [Observation(2024, 1m), Observation(2025, decimal.MaxValue)], 2025);
        Assert.Equal(FinanceComparisonStatus.ArithmeticOverflow, differenceOverflow.Status);
        Assert.Equal(FinanceComparisonStatus.ArithmeticOverflow, growthOverflow.Status);
        Assert.Null(differenceOverflow.Difference);
        Assert.Null(growthOverflow.GrowthPercent);
    }

    [Fact]
    public void AnnualNimCardUsesAnnualMetricAndKeepsFourthQuarterSeparate()
    {
        var company = ReadCompany("2891");
        var annual = FinanceAnalysisCalculator.BuildCards(company, 2025)
            .Single(x => x.Id == "earnings").Comparisons.Single(x => x.Definition.Id == "nim");
        Assert.Equal(1.40m, annual.PreviousObservation!.Value);
        Assert.Equal(1.56m, annual.CurrentObservation!.Value);
        Assert.Equal(16m, annual.BasisPointChange);
        Assert.Equal("全年", annual.PeriodTypeLabel);
        Assert.DoesNotContain(annual.PreviousObservations.Concat(annual.CurrentObservations), x => x.Metric == "第四季淨利息收益率 NIM");

        var onlyQuarterly = ReadCompany("2884");
        var missingAnnual = FinanceAnalysisCalculator.BuildCards(onlyQuarterly, 2025)
            .Single(x => x.Id == "earnings").Comparisons.Single(x => x.Definition.Id == "nim");
        Assert.Equal(FinanceComparisonStatus.MissingObservation, missingAnnual.Status);
        Assert.Null(missingAnnual.PercentagePointChange);
    }

    [Theory]
    [InlineData("2881")]
    [InlineData("2882")]
    [InlineData("2884")]
    [InlineData("2885")]
    [InlineData("2891")]
    public void ExistingFiveCompaniesReceiveThreeCardsWithExplicitMissingOrComparisonResults(string stockNo)
    {
        var cards = FinanceAnalysisCalculator.BuildCards(ReadCompany(stockNo), 2025);
        Assert.Equal(new[] { "earnings", "quality", "capital" }, cards.Select(x => x.Id));
        Assert.All(cards, card =>
        {
            Assert.NotEmpty(card.Comparisons);
            Assert.NotEmpty(card.NextQuestions);
            Assert.Contains("歷史變化", card.Limitations);
            Assert.All(card.Comparisons, comparison => Assert.NotEmpty(comparison.Message));
        });
    }

    [Fact]
    public void OriginalFiveCompanyVersionsAreNotSilentlyMerged()
    {
        var cards = FinanceAnalysisCalculator.BuildCards(ReadCompany("2884"), 2025);
        var nii = cards.Single(x => x.Id == "earnings").Comparisons.Single(x => x.Definition.Id == "nii");
        Assert.Equal(FinanceComparisonStatus.IncompatibleMetadata, nii.Status);
        Assert.Null(nii.GrowthPercent);
        Assert.Equal("玉山金控", nii.Definition.Entity);
        Assert.Contains("來源版本", nii.Message);

        var ctbc = FinanceAnalysisCalculator.BuildCards(ReadCompany("2891"), 2025);
        Assert.All(ctbc.SelectMany(x => x.Comparisons), x => Assert.Equal(FinanceComparisonStatus.Comparable, x.Status));
    }

    [Theory]
    [InlineData(1900)]
    [InlineData(10000)]
    public void ComparisonRejectsOutOfRangeYear(int year) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => FinanceAnalysisCalculator.Compare(Amount(), [], year));

    private static FinanceAnalysisDefinition Amount() => new("nii", "earnings", "淨利息收益", "測試銀行",
        "新臺幣百萬元", FinanceMeasurementPeriod.Annual, FinanceChangeKind.GrowthPercent, "淨利息收益");
    private static FinanceAnalysisDefinition Ratio() => new("car", "capital", "淨利息收益", "測試銀行",
        "%", FinanceMeasurementPeriod.YearEnd, FinanceChangeKind.PercentagePoints, "資本適足率");

    private static FinanceResearchObservation Observation(int year, decimal? value, string unit = "新臺幣百萬元") => new()
    {
        Category = "business", Period = $"{year}FY", Metric = "淨利息收益", Value = value,
        Unit = unit, Entity = "測試銀行", Basis = "同口徑合併資料", AccountingRegime = "同會計制度",
        SourceName = "測試官方資料", SourceUrl = "https://example.com/report.pdf", SourcePage = "第 1 頁",
        SourceVersion = "相同簡報的兩期比較欄", PublishedOn = new DateOnly(2026, 3, 12),
        AsOfDate = new DateOnly(year, 12, 31), DateBasis = "periodEnd"
    };

    private static void ChangeMetadata(FinanceResearchObservation observation, string field)
    {
        switch (field)
        {
            case "unit": observation.Unit = "新臺幣億元"; break;
            case "basis": observation.Basis = "不同個體範圍"; break;
            case "regime": observation.AccountingRegime = "不同制度"; break;
            case "version": observation.SourceVersion = "不同來源版本"; break;
            default: throw new ArgumentOutOfRangeException(nameof(field));
        }
    }

    private static FinanceResearchCompany ReadCompany(string stockNo)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        foreach (var file in new[] { "finance-research-ctbc.json", "finance-research-esun-yuanta.json", "finance-research-fubon-cathay.json" })
        {
            var document = JsonSerializer.Deserialize<FinanceResearchDocument>(
                File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "ResearchData", file)), options)!;
            var company = document.Companies.SingleOrDefault(x => x.StockNo == stockNo);
            if (company is not null) return company;
        }
        throw new InvalidOperationException($"找不到測試公司 {stockNo}");
    }
}
