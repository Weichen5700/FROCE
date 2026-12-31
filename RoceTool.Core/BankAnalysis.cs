namespace RoceTool.Core;

public sealed record BankMetricDefinition(string Id, string Name, string Unit, string PeriodType, string Category);
public sealed record BankCapitalBridge(bool Available, string Message,
    decimal? PreviousRatio = null, decimal? CurrentRatio = null, decimal? CapitalEffectPoints = null,
    decimal? RwaEffectPoints = null, decimal? TotalChangePoints = null);

public static class BankAnalysisCalculator
{
    public static IReadOnlyDictionary<string, BankMetricDefinition> Metrics { get; } = new BankMetricDefinition[]
    {
        new("total-assets", "總資產", "新臺幣百萬元", "periodEnd", "business"),
        new("deposits", "存款總額", "新臺幣百萬元", "periodEnd", "business"),
        new("loans", "放款總額", "新臺幣百萬元", "periodEnd", "business"),
        new("npl-amount", "逾期放款金額", "新臺幣百萬元", "periodEnd", "quality"),
        new("loan-loss-reserves", "備抵呆帳金額", "新臺幣百萬元", "periodEnd", "quality"),
        new("npl-ratio", "逾放比率", "%", "periodEnd", "quality"),
        new("npl-coverage", "逾放覆蓋率", "%", "periodEnd", "quality"),
        new("loan-growth", "放款成長率", "%", "annual", "business"),
        new("deposit-growth", "存款成長率", "%", "annual", "business"),
        new("nii", "淨利息收益", "新臺幣百萬元", "annual", "business"),
        new("fees", "淨手續費收益", "新臺幣百萬元", "annual", "business"),
        new("net-income", "本期淨利", "新臺幣百萬元", "annual", "business"),
        new("operating-expenses", "營業費用", "新臺幣百萬元", "annual", "business"),
        new("loan-loss-expense", "放款呆帳費用", "新臺幣百萬元", "annual", "quality"),
        new("net-revenue", "淨收益", "新臺幣百萬元", "annual", "business"),
        new("nim", "淨利息收益率", "%", "annual", "business"),
        new("cost-efficiency", "成本效率比", "%", "annual", "business"),
        new("credit-cost", "信用成本率", "%", "annual", "quality"),
        new("cet1-capital", "普通股權益第一類資本淨額", "新臺幣百萬元", "periodEnd", "capital"),
        new("tier1-capital", "第一類資本淨額", "新臺幣百萬元", "periodEnd", "capital"),
        new("total-capital", "自有資本合計", "新臺幣百萬元", "periodEnd", "capital"),
        new("rwa", "風險性資產 RWA", "新臺幣百萬元", "periodEnd", "capital"),
        new("cet1-ratio", "普通股權益第一類資本比率 CET1", "%", "periodEnd", "capital"),
        new("tier1-ratio", "第一類資本比率", "%", "periodEnd", "capital"),
        new("car", "資本適足率 CAR", "%", "periodEnd", "capital")
    }.ToDictionary(x => x.Id);

    public static FinanceMetricComparison Compare(IEnumerable<FinanceResearchObservation> observations,
        string metricId, string bankName, int year)
    {
        var metric = Metrics[metricId];
        var candidates = observations.Where(x => x.MetricId == metricId).ToArray();
        var selected = candidates.Where(x => x.Period == $"{year - 1}FY" || x.Period == $"{year}FY").ToArray();
        var definition = new FinanceAnalysisDefinition(metricId, metric.Category,
            selected.Length > 0 ? selected[0].Metric : metric.Name,
            selected.Length > 0 ? selected[0].Entity : bankName, metric.Unit,
            metric.PeriodType == "annual" ? FinanceMeasurementPeriod.Annual : FinanceMeasurementPeriod.YearEnd,
            metric.Unit == "%" ? FinanceChangeKind.PercentagePoints : FinanceChangeKind.GrowthPercent, metric.Name);
        if (selected.Select(x => (x.Metric, x.Entity)).Distinct().Count() > 1)
            return new(definition, year - 1, year, FinanceComparisonStatus.IncompatibleMetadata,
                "指標名稱或主體不同，保留原值並停止自動比較。",
                selected.Where(x => x.Period == $"{year - 1}FY").ToArray(),
                selected.Where(x => x.Period == $"{year}FY").ToArray());
        return FinanceAnalysisCalculator.Compare(definition, candidates, year);
    }

    public static IReadOnlyList<FinanceAnalysisCard> BuildCards(BankResearchProfile profile, int year)
    {
        var observations = profile.Bank.Observations;
        FinanceMetricComparison[] CompareAll(string[] ids) => ids.Select(id => Compare(observations, id, profile.Bank.Name, year)).ToArray();
        var earnings = new[] { "deposits", "loans", "nii", "fees", "nim", "cost-efficiency", "operating-expenses" }
            .Where(id => id is "deposits" or "loans" || observations.Any(x => x.MetricId == id)).ToArray();
        return new FinanceAnalysisCard[]
        {
            new("bank-operating", "成長與資金來源", "放款擴張時，存款與獲利是否跟得上？",
                "存放款為期末存量。利息、手續費與 NIM 仍以已收錄資料為準；成長差異不能單獨解釋原因。",
                ["放款成長是否由特定產業、房貸或幣別帶動？", "存款組成與資金成本如何改變？"], CompareAll(earnings)),
            new("bank-quality", "資產品質", "放款增加時，逾放金額與備抵如何變化？",
                "逾放與備抵是存量；尚不能取代新增逾放、淨核銷與信用成本等流量資料。",
                ["逾放比率下降是否只是放款分母擴張？", "新增逾放、核銷與信用成本是否支持相同觀察？"],
                CompareAll(new[] { "npl-amount", "loan-loss-reserves", "npl-ratio", "npl-coverage", "loan-loss-expense" }
                    .Where(id => id != "loan-loss-expense" || observations.Any(x => x.MetricId == id)).ToArray())),
            new("bank-capital", "資本結構", "CAR 與 CET1 的變化是否一致？",
                "各期適用的監理規定可能不同；比率變化包含制度影響，也不等於母公司可配現金。",
                ["資本金額與 RWA 分別如何變化？", "子公司上繳、母公司現金與分配限制是否已核對？"],
                CompareAll(["car", "cet1-ratio"]))
        };
    }

    public static BankCapitalBridge CapitalBridge(FinanceMetricComparison capital, FinanceMetricComparison rwa)
    {
        if (!capital.HasComparableChange || !rwa.HasComparableChange)
            return new(false, "缺少可比較的兩期 CET1 資本金額或 RWA，未推估比率變動來源。");
        var c0 = capital.PreviousObservation!;
        var c1 = capital.CurrentObservation!;
        var r0 = rwa.PreviousObservation!;
        var r1 = rwa.CurrentObservation!;
        if (capital.Definition.Id != "cet1-capital" || rwa.Definition.Id != "rwa" ||
            capital.PreviousYear != rwa.PreviousYear || capital.CurrentYear != rwa.CurrentYear ||
            capital.Definition.PeriodType != FinanceMeasurementPeriod.YearEnd || rwa.Definition.PeriodType != FinanceMeasurementPeriod.YearEnd ||
            c0.AsOfDate != r0.AsOfDate || c1.AsOfDate != r1.AsOfDate ||
            c0.AsOfDate != new DateOnly(capital.PreviousYear, 12, 31) || c1.AsOfDate != new DateOnly(capital.CurrentYear, 12, 31) ||
            c0.Value is null || c1.Value is null ||
            c0.Entity != r0.Entity || c1.Entity != r1.Entity || c0.Unit != r0.Unit || c1.Unit != r1.Unit ||
            c0.Basis != r0.Basis || c1.Basis != r1.Basis || c0.AccountingRegime != r0.AccountingRegime ||
            c1.AccountingRegime != r1.AccountingRegime || c0.SourceUrl != r0.SourceUrl || c1.SourceUrl != r1.SourceUrl ||
            c0.SourceVersion != r0.SourceVersion || c1.SourceVersion != r1.SourceVersion ||
            r0.Value is null or <= 0m || r1.Value is null or <= 0m)
            return new(false, "資本與 RWA 的主體、單位、範圍或文件版本不一致，或分母無效，停止拆解。");
        try
        {
            var before = c0.Value!.Value / r0.Value.Value * 100m;
            var after = c1.Value!.Value / r1.Value.Value * 100m;
            var interim = c1.Value.Value / r0.Value.Value * 100m;
            return new(true, "先固定前期 RWA 計算資本變動，再更新 RWA；分配順序會影響各項貢獻。這是金額的算術拆解，包含監理計算規定影響，未證明營運原因。",
                before, after, interim - before, after - interim, after - before);
        }
        catch (OverflowException) { return new(false, "計算超出可表示範圍，未顯示推估結果。"); }
    }
}
