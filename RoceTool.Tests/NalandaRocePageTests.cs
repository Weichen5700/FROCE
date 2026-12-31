using RoceTool.Web.Pages.Philosophy;

namespace RoceTool.Tests;

public sealed class NalandaRocePageTests
{
    private static readonly NalandaRoceModel Model = new();

    [Fact]
    public void HoldingQuartersAreUniqueChronologicalAndEndAtTheLastReportedQuarter()
    {
        var quarters = Model.NalandaHoldings.Select(x => x.Quarter).ToArray();
        Assert.Equal(quarters.Length, quarters.Distinct().Count());
        Assert.Equal(quarters.OrderBy(x => x, StringComparer.Ordinal), quarters);
        Assert.Equal("2016-03", quarters[0]);
        Assert.Equal("2026-09", quarters[^1]);
    }

    [Fact]
    public void ShareCountOnlyRisesThroughBonusIssuesAndRatioStaysFlat()
    {
        // 送股：2:5（2016-07-15 除權）與 1:5（2023-09-22 除權）只增加股數，不改變持股比率。
        var bonusQuarters = new Dictionary<string, decimal> { ["2016-09"] = 1.4m, ["2023-09"] = 1.2m };
        var rows = Model.NalandaHoldings;

        for (var i = 1; i < rows.Count; i++)
        {
            var previous = rows[i - 1];
            var current = rows[i];
            if (bonusQuarters.TryGetValue(current.Quarter, out var factor))
            {
                Assert.True(Math.Abs(current.Shares - previous.Shares * factor) < 1m, current.Quarter);
                Assert.Equal(previous.HoldingPercent, current.HoldingPercent);
                continue;
            }

            Assert.True(current.Shares <= previous.Shares, $"unexplained share increase in {current.Quarter}");
            if (current.Shares == previous.Shares)
            {
                Assert.Equal(previous.HoldingPercent, current.HoldingPercent);
            }
            else
            {
                Assert.True(current.HoldingPercent < previous.HoldingPercent, current.Quarter);
            }
        }
    }

    [Fact]
    public void SplitAdjustedShareCountLinksAnnualReportToQuarterlySeries()
    {
        // 2015-01-08 面值 ₹2 → ₹1 分割，2013-03-31 的 18,124,788 股等於 2016-03 的 36,249,576 股。
        var lastAnnual = Model.AnnualReportHoldings[^1];
        Assert.Equal("2013-03-31", lastAnnual.AsOf);
        Assert.Equal(18_124_788m, lastAnnual.Shares);
        Assert.Equal(36_249_576m, Model.NalandaHoldings[0].Shares);
        Assert.Equal(lastAnnual.Shares * 2m, Model.NalandaHoldings[0].Shares);
    }

    [Theory]
    [InlineData("25%", "6,751.93", "1,856", "1,568.47", "63.27", "27.5%", "24.2%")]
    [InlineData("22%", "7,491.38", "1,833", "1,488.10", "57.57", "24.5%", "20.6%")]
    public void RoceCheckFiguresRecomputeFromTheReportedAnnualReportValues(
        string reported, string capitalEmployed, string operatingProfit, string pbt, string financeCost,
        string operatingProfitOverCapital, string ebitOverCapital)
    {
        var row = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("核對①", StringComparison.Ordinal));
        var other = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("核對②", StringComparison.Ordinal));
        var published = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("公布的 ROCE", StringComparison.Ordinal));
        var isFy2026 = reported == "22%";

        var ce = decimal.Parse(capitalEmployed);
        var op = decimal.Parse(operatingProfit);
        var ebit = decimal.Parse(pbt) + decimal.Parse(financeCost);

        Assert.Equal(operatingProfitOverCapital, (isFy2026 ? row.Fy2026 : row.Fy2025));
        Assert.Equal(ebitOverCapital, (isFy2026 ? other.Fy2026 : other.Fy2025));
        Assert.Equal(reported, isFy2026 ? published.Fy2026 : published.Fy2025);

        Assert.Equal(operatingProfitOverCapital, $"{Math.Round(op / ce * 100m, 1)}%");
        Assert.Equal(ebitOverCapital, $"{Math.Round(ebit / ce * 100m, 1)}%");
        // 兩個自算值都對不上公布值：口徑不同，頁面不可暗示 ROCE 是年報公式算出來的。
        Assert.NotEqual(reported, operatingProfitOverCapital);
        Assert.NotEqual(reported, ebitOverCapital);
    }

    [Fact]
    public void CapitalEmployedRowEqualsTotalAssetsMinusCurrentLiabilities()
    {
        var totalAssets = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("合併總資產", StringComparison.Ordinal));
        var currentLiabilities = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("合併流動負債", StringComparison.Ordinal));
        var capitalEmployed = Model.RoceCheckFigures.Single(x => x.Item.StartsWith("資本投入", StringComparison.Ordinal));

        Assert.Equal("6,751.93", $"{decimal.Parse(totalAssets.Fy2025) - decimal.Parse(currentLiabilities.Fy2025):N2}");
        Assert.Equal("7,491.38", $"{decimal.Parse(totalAssets.Fy2026) - decimal.Parse(currentLiabilities.Fy2026):N2}");
        Assert.Equal(capitalEmployed.Fy2025, $"{decimal.Parse(totalAssets.Fy2025) - decimal.Parse(currentLiabilities.Fy2025):N2}");
        Assert.Equal(capitalEmployed.Fy2026, $"{decimal.Parse(totalAssets.Fy2026) - decimal.Parse(currentLiabilities.Fy2026):N2}");
    }

    [Fact]
    public void MajorRiskRowsCoverTheSixCategoriesFromThePhilosophyPage()
    {
        var expected = new[]
        {
            "不誠信的經營者", "主要依賴翻轉承諾", "高負債與槓桿依賴",
            "連續併購者", "競爭結構尚未明朗", "所有者與一般股東利益未對齊"
        };
        Assert.Equal(expected, Model.MajorRiskChecks.Select(x => x.Category));
    }

    [Fact]
    public void PurchaseAndTrimDisclosuresSayTheReasonsAreNotPublic()
    {
        var add = Model.DisclosureVisibility.Single(x => x.Topic == "後續加碼");
        var trim = Model.DisclosureVisibility.Single(x => x.Topic == "減碼");
        var purchase = Model.DisclosureVisibility.Single(x => x.Topic == "首次買入（2009）");

        Assert.Contains("沒有與送股無關的股數增加", add.Visibility);
        Assert.Contains("理由未公開", trim.Note);
        Assert.Contains("未見買入理由原文", purchase.Visibility);
    }
}
