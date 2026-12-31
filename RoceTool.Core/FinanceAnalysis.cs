using System.Globalization;

namespace RoceTool.Core;

public enum FinanceMeasurementPeriod { Annual, YearEnd, FourthQuarter }
public enum FinanceChangeKind { GrowthPercent, PercentagePoints }
public enum FinanceComparisonStatus
{
    Comparable,
    MissingObservation,
    MissingValue,
    AmbiguousObservations,
    IncompatibleMetadata,
    InvalidMetadata,
    NonPositiveBase,
    ArithmeticOverflow
}

// Definitions are an explicit allowlist. An FY storage label alone does not identify
// a full-year flow, a year-end balance, or the fourth-quarter NIM.
public sealed record FinanceAnalysisDefinition(string Id, string CardId, string Metric,
    string Entity, string Unit, FinanceMeasurementPeriod PeriodType,
    FinanceChangeKind ChangeKind, string DisplayName);

public sealed record FinanceMetricComparison(FinanceAnalysisDefinition Definition,
    int PreviousYear, int CurrentYear, FinanceComparisonStatus Status, string Message,
    IReadOnlyList<FinanceResearchObservation> PreviousObservations,
    IReadOnlyList<FinanceResearchObservation> CurrentObservations,
    decimal? Difference = null, decimal? GrowthPercent = null,
    decimal? PercentagePointChange = null, decimal? BasisPointChange = null)
{
    public FinanceResearchObservation? PreviousObservation =>
        PreviousObservations.Count == 1 ? PreviousObservations[0] : null;
    public FinanceResearchObservation? CurrentObservation =>
        CurrentObservations.Count == 1 ? CurrentObservations[0] : null;
    public bool HasComparableChange => Status == FinanceComparisonStatus.Comparable;
    public string PeriodTypeLabel => Definition.PeriodType switch
    {
        FinanceMeasurementPeriod.Annual => "全年",
        FinanceMeasurementPeriod.YearEnd => "年底",
        FinanceMeasurementPeriod.FourthQuarter => "第四季單季",
        _ => "未定義"
    };
    public string ChangeDisplay => HasComparableChange
        ? Definition.ChangeKind == FinanceChangeKind.GrowthPercent
            ? $"{Signed(GrowthPercent!.Value)}%"
            : $"{Signed(PercentagePointChange!.Value)} 個百分點（{Signed(BasisPointChange!.Value)} bp）"
        : "無法直接比較";

    private static string Signed(decimal value) => value.ToString("+0.##;-0.##;0", CultureInfo.InvariantCulture);
}

public sealed record FinanceAnalysisCard(string Id, string Title, string Question,
    string Limitations, IReadOnlyList<string> NextQuestions,
    IReadOnlyList<FinanceMetricComparison> Comparisons);

public static class FinanceAnalysisCalculator
{
    public const string EvidenceLimit = "這些是歷史變化，未完成來源核驗的紀錄仍須核對原檔；數值可比較不等於成長歸因或股利安全。";

    public static IReadOnlyList<FinanceAnalysisCard> BuildCards(FinanceResearchCompany company, int currentYear = 2025)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(company.Observations);
        ValidateYear(currentYear);
        var definitions = DefinitionsFor(company.StockNo);
        return Array.AsReadOnly(new[]
        {
            Build("earnings", "獲利變化", "利息與手續費如何變化，還缺哪些資料才能理解來源？",
                ["平均生息資產、放款結構及資金成本能否解釋利息變化？", "手續費成長來自哪些業務，是否集中？" ]),
            Build("quality", "資產品質", "逾放與備抵比率是否同向變化，應追查什麼？",
                ["逾放金額、備抵金額與總放款如何變動？", "新增逾放、核銷與信用成本是否支持相同觀察？" ]),
            Build("capital", "資本結構", "不同層級資本比率如何變化，還不能回答什麼？",
                ["資本金額與風險性資產 RWA 分別如何變化？", "母公司現金、子公司上繳與分配限制是否已核對？" ])
        });

        FinanceAnalysisCard Build(string id, string title, string question, string[] questions) =>
            new(id, title, question, EvidenceLimit, Array.AsReadOnly(questions),
                Array.AsReadOnly(definitions.Where(x => x.CardId == id)
                    .Select(x => Compare(x, company.Observations, currentYear)).ToArray()));
    }

    public static FinanceMetricComparison Compare(FinanceAnalysisDefinition definition,
        IEnumerable<FinanceResearchObservation> observations, int currentYear)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(observations);
        ValidateYear(currentYear);
        var previousYear = currentYear - 1;
        var matched = observations.Where(x => x.Metric == definition.Metric && x.Entity == definition.Entity).ToArray();
        var previous = Array.AsReadOnly(matched.Where(x => x.Period == $"{previousYear}FY").ToArray());
        var current = Array.AsReadOnly(matched.Where(x => x.Period == $"{currentYear}FY").ToArray());

        FinanceMetricComparison Result(FinanceComparisonStatus status, string message,
            decimal? difference = null, decimal? growth = null, decimal? points = null, decimal? bp = null) =>
            new(definition, previousYear, currentYear, status, message, previous, current, difference, growth, points, bp);

        if (previous.Count > 1 || current.Count > 1)
            return Result(FinanceComparisonStatus.AmbiguousObservations,
                "同一期有多筆紀錄或版本，請先指定並複核比較版本；未自動挑選其中一筆。");
        if (previous.Count == 0 || current.Count == 0)
            return Result(FinanceComparisonStatus.MissingObservation,
                $"缺少 {string.Join("、", new[] { previous.Count == 0 ? $"{previousYear}FY" : null, current.Count == 0 ? $"{currentYear}FY" : null }.Where(x => x is not null))} 的指定主體與指標資料。");

        var before = previous[0];
        var after = current[0];
        if (before.Value is null || after.Value is null)
            return Result(FinanceComparisonStatus.MissingValue, "至少一期未量化；保留未知，不補零或推估。");
        if (!ValidDefinition(definition) || !ValidMetadata(before, previousYear) || !ValidMetadata(after, currentYear))
            return Result(FinanceComparisonStatus.InvalidMetadata,
                "指標定義、期末日期或必要來源／口徑資訊不完整，停止自動比較。");

        var differences = new List<string>();
        if (before.Unit != definition.Unit || after.Unit != definition.Unit) differences.Add("單位");
        if (before.Basis != after.Basis) differences.Add("口徑");
        if (before.AccountingRegime != after.AccountingRegime) differences.Add("會計／監理制度");
        if (before.SourceVersion != after.SourceVersion &&
            (string.IsNullOrWhiteSpace(before.ComparisonSeries) || before.ComparisonSeries != after.ComparisonSeries))
            differences.Add("來源版本／未複核比較序列");
        if (!MatchesPeriodType(before, definition.PeriodType) || !MatchesPeriodType(after, definition.PeriodType))
            differences.Add("量測期間類型");
        if (differences.Count != 0)
            return Result(FinanceComparisonStatus.IncompatibleMetadata,
                $"{string.Join("、", differences)}不一致，請先核對定義或重編資料；未計算差值。");

        try
        {
            var difference = after.Value.Value - before.Value.Value;
            if (definition.ChangeKind == FinanceChangeKind.PercentagePoints)
                return Result(FinanceComparisonStatus.Comparable,
                    "比率原值以百分比儲存；差值使用百分點，1 個百分點 = 100 bp。",
                    difference: difference, points: difference, bp: difference * 100m);
            if (before.Value <= 0m)
                return Result(FinanceComparisonStatus.NonPositiveBase,
                    "基期為零或負值，僅列金額差額，不計一般成長率。", difference: difference);
            return Result(FinanceComparisonStatus.Comparable,
                "成長率 =（本期 − 前期）／前期；這是變化描述，尚未拆解原因。",
                difference: difference, growth: difference / before.Value.Value * 100m);
        }
        catch (OverflowException)
        {
            return Result(FinanceComparisonStatus.ArithmeticOverflow, "計算超出可表示範圍，未顯示推估結果。");
        }
    }

    private static bool ValidDefinition(FinanceAnalysisDefinition definition) =>
        !string.IsNullOrWhiteSpace(definition.Id) && !string.IsNullOrWhiteSpace(definition.CardId) &&
        !string.IsNullOrWhiteSpace(definition.Metric) && !string.IsNullOrWhiteSpace(definition.Entity) &&
        !string.IsNullOrWhiteSpace(definition.Unit) && !string.IsNullOrWhiteSpace(definition.DisplayName) &&
        Enum.IsDefined(definition.PeriodType) && Enum.IsDefined(definition.ChangeKind) &&
        (definition.ChangeKind != FinanceChangeKind.PercentagePoints || definition.Unit == "%");

    private static bool ValidMetadata(FinanceResearchObservation observation, int year) =>
        observation.DateBasis == "periodEnd" && observation.AsOfDate == new DateOnly(year, 12, 31) &&
        !string.IsNullOrWhiteSpace(observation.Basis) && !string.IsNullOrWhiteSpace(observation.AccountingRegime) &&
        !string.IsNullOrWhiteSpace(observation.SourceVersion) && !string.IsNullOrWhiteSpace(observation.SourceName) &&
        Uri.TryCreate(observation.SourceUrl, UriKind.Absolute, out var source) && source.Scheme == Uri.UriSchemeHttps &&
        string.IsNullOrEmpty(source.UserInfo);

    private static bool MatchesPeriodType(FinanceResearchObservation observation, FinanceMeasurementPeriod period) =>
        string.IsNullOrEmpty(observation.PeriodType) || observation.PeriodType == (period switch
        {
            FinanceMeasurementPeriod.Annual => "annual",
            FinanceMeasurementPeriod.YearEnd => "periodEnd",
            FinanceMeasurementPeriod.FourthQuarter => "quarter",
            _ => ""
        });

    private static void ValidateYear(int currentYear)
    {
        if (currentYear is < 1901 or > 9999) throw new ArgumentOutOfRangeException(nameof(currentYear));
    }

    private static FinanceAnalysisDefinition[] DefinitionsFor(string stockNo)
    {
        return stockNo switch
        {
            "2891" =>
            [
                Amount("nii", "earnings", "淨利息收益 NII", "中國信託商業銀行及子公司", "新臺幣百萬元"),
                Ratio("nim", "earnings", "年度淨利息收益率 NIM", "中國信託商業銀行及子公司", FinanceMeasurementPeriod.Annual),
                Amount("fees", "earnings", "淨手續費收益", "中國信託商業銀行及子公司", "新臺幣百萬元"),
                Ratio("npl", "quality", "銀行逾期放款比率 NPL", "中國信託商業銀行及子公司"),
                Ratio("coverage", "quality", "逾期放款覆蓋率", "中國信託商業銀行及子公司"),
                Ratio("car", "capital", "銀行合併資本適足率 CAR", "中國信託商業銀行及子公司"),
                Ratio("cet1", "capital", "銀行合併普通股權益第一類資本比率 CET1", "中國信託商業銀行及子公司")
            ],
            "2884" =>
            [
                Amount("nii", "earnings", "淨利息收入", "玉山金控", "新臺幣百萬元"),
                Ratio("nim", "earnings", "年度淨利息收益率 NIM", "玉山銀行", FinanceMeasurementPeriod.Annual),
                Amount("fees", "earnings", "淨手續費收入", "玉山金控", "新臺幣百萬元"),
                Ratio("npl", "quality", "逾期放款比率 NPL", "玉山銀行"),
                Ratio("coverage", "quality", "逾期放款覆蓋率", "玉山銀行"),
                Ratio("holding-car", "capital", "金控資本適足率", "玉山金控"),
                Ratio("cet1", "capital", "普通股權益比率 CET1", "玉山銀行")
            ],
            "2885" =>
            [
                Amount("nii", "earnings", "淨利息收益 NII", "元大銀行", "新臺幣百萬元"),
                Ratio("nim", "earnings", "年度淨利息收益率 NIM", "元大銀行", FinanceMeasurementPeriod.Annual),
                Amount("fees", "earnings", "淨手續費收益", "元大銀行", "新臺幣百萬元"),
                Ratio("npl", "quality", "逾期放款比率 NPL", "元大銀行"),
                Ratio("coverage", "quality", "逾期放款覆蓋率", "元大銀行"),
                Ratio("holding-car", "capital", "金控資本適足率", "元大金控"),
                Ratio("cet1", "capital", "普通股權益比率 CET1", "元大銀行")
            ],
            "2881" =>
            [
                Ratio("nii-yoy", "earnings", "利息淨收益年增率", "台北富邦銀行", FinanceMeasurementPeriod.Annual),
                Ratio("nim", "earnings", "年度淨利息收益率 NIM", "台北富邦銀行", FinanceMeasurementPeriod.Annual),
                Ratio("fees-yoy", "earnings", "手續費淨收益年增率", "台北富邦銀行", FinanceMeasurementPeriod.Annual),
                Ratio("npl", "quality", "逾期放款比率 NPL", "台北富邦銀行"),
                Ratio("coverage", "quality", "逾期放款覆蓋率", "台北富邦銀行"),
                Ratio("holding-car", "capital", "集團資本適足率", "富邦金控"),
                Ratio("cet1", "capital", "普通股權益比率 CET1", "台北富邦銀行")
            ],
            "2882" =>
            [
                Amount("nii", "earnings", "利息淨收益", "國泰世華銀行", "新台幣百萬元"),
                Ratio("nim", "earnings", "年度淨利息收益率 NIM", "國泰世華銀行", FinanceMeasurementPeriod.Annual),
                Amount("fees", "earnings", "手續費淨收益", "國泰世華銀行", "新台幣百萬元"),
                Ratio("npl", "quality", "逾期放款比率", "國泰世華銀行"),
                Ratio("coverage", "quality", "逾期放款覆蓋率", "國泰世華銀行"),
                Ratio("holding-car", "capital", "金控資本適足率", "國泰金控"),
                Ratio("cet1", "capital", "普通股權益比率CET1", "國泰世華銀行")
            ],
            _ => []
        };
    }

    private static FinanceAnalysisDefinition Amount(string id, string card, string metric, string entity, string unit) =>
        new(id, card, metric, entity, unit, FinanceMeasurementPeriod.Annual, FinanceChangeKind.GrowthPercent, metric);
    private static FinanceAnalysisDefinition Ratio(string id, string card, string metric, string entity,
        FinanceMeasurementPeriod period = FinanceMeasurementPeriod.YearEnd) =>
        new(id, card, metric, entity, "%", period, FinanceChangeKind.PercentagePoints, metric);
}
