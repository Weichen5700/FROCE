using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RoceTool.Web.Pages.Philosophy;

public sealed class NalandaRoceModel : PageModel
{
    public IReadOnlyList<AnnualReportHoldingRow> AnnualReportHoldings { get; } =
    [
        new("2012-03-31", 19277648m, 5.57m, "2012-13 年報「持股 5% 以上股東」附註"),
        new("2013-03-31", 18124788m, 5.23m, "同上；比 2012-03-31 少 1,152,860 股")
    ];

    public IReadOnlyList<NalandaHoldingPoint> NalandaHoldings { get; } =
    [
        new("2016-03", 36249576m, 5.23m, "彙整資料起始季；2015-01-08 面值 ₹2→₹1 分割後，等於 2013-03 的 18,124,788 股 ×2"),
        new("2016-06", 36249576m, 5.23m, "不變"),
        new("2016-09", 50749406m, 5.23m, "送股 2:5（2016-07-15 除權）：36,249,576 × 1.4"),
        new("2016-12", 50749406m, 5.23m, "不變"),
        new("2017-03", 50749406m, 5.23m, "不變"),
        new("2017-06", 50749406m, 5.23m, "不變"),
        new("2017-09", 50749406m, 5.23m, "不變"),
        new("2017-12", 50749406m, 5.23m, "不變"),
        new("2018-03", 46719295m, 4.81m, "比 2017-12 少 4,030,111 股"),
        new("2018-06", 46719295m, 4.81m, "不變"),
        new("2018-12", 46719295m, 4.81m, "不變；彙整資料缺 2018-09 一季"),
        new("2019-03", 39074295m, 4.02m, "比 2018-12 少 7,645,000 股"),
        new("2019-06", 39074295m, 4.02m, "不變"),
        new("2019-09", 39074295m, 4.02m, "不變"),
        new("2019-12", 39074295m, 4.02m, "不變"),
        new("2020-03", 39074295m, 4.02m, "不變"),
        new("2020-06", 39074295m, 4.02m, "不變"),
        new("2020-09", 39074295m, 4.02m, "不變"),
        new("2020-12", 39074295m, 4.02m, "不變"),
        new("2021-03", 39074295m, 4.02m, "不變"),
        new("2021-06", 39074295m, 4.02m, "不變"),
        new("2021-09", 39074295m, 4.02m, "不變"),
        new("2021-12", 39074295m, 4.02m, "不變"),
        new("2022-03", 39074295m, 4.02m, "不變"),
        new("2022-06", 39074295m, 4.02m, "不變"),
        new("2022-09", 39074295m, 4.02m, "不變"),
        new("2022-12", 39074295m, 4.02m, "不變"),
        new("2023-03", 39074295m, 4.02m, "不變"),
        new("2023-06", 39074295m, 4.02m, "不變"),
        new("2023-09", 46889154m, 4.02m, "送股 1:5（2023-09-22 除權）：39,074,295 × 1.2"),
        new("2023-12", 43116154m, 3.70m, "比 2023-09 少 3,773,000 股"),
        new("2024-03", 42825828m, 3.67m, "少 290,326 股"),
        new("2024-06", 42825828m, 3.67m, "不變"),
        new("2024-09", 42825828m, 3.67m, "不變"),
        new("2024-12", 34106807m, 2.93m, "比 2024-09 少 8,719,021 股；BSE 申報只載其中 2024-12-02 賣出 2,000,000 股"),
        new("2025-03", 34106807m, 2.93m, "不變"),
        new("2025-06", 34106807m, 2.93m, "不變"),
        new("2025-09", 34106807m, 2.93m, "不變"),
        new("2025-12", 34106807m, 2.93m, "不變"),
        new("2026-03", 30159374m, 2.59m, "比 2025-12 少 3,947,433 股"),
        new("2026-06", 30159374m, 2.59m, "不變"),
        new("2026-09", 30159374m, 2.59m, "不變")
    ];

    public IReadOnlyList<RoceHistoryPoint> RoceHistory { get; } =
    [
        new(2026, 22m),
        new(2025, 25m),
        new(2024, 28m),
        new(2023, 24m),
        new(2022, 26m),
        new(2021, 27m),
        new(2020, 28m),
        new(2019, 27m),
        new(2018, 29m),
        new(2017, 31m),
        new(2016, 30m),
        new(2015, 25m)
    ];

    public IReadOnlyList<RoceResearchRow> RoceRows { get; } =
    [
        new(2026, 11880m, 1833m, 15m, 10035m, 22m, 1540m, 1037m),
        new(2025, 11545m, 1856m, 16m, 9125m, 25m, 1269m, 845m),
        new(2024, 11199m, 1861m, 17m, 8368m, 28m, 1591m, 1321m),
        new(2023, 10568m, 1478m, 14m, 7966m, 24m, 976m, 232m),
        new(2022, 8762m, 1331m, 15m, 7211m, 26m, 566m, -193m),
        new(2021, 6818m, 1182m, 17m, 5918m, 27m, 796m, 611m),
        new(2020, 6366m, 1053m, 17m, 4900m, 28m, 725m, 294m),
        new(2019, 6062m, 935m, 15m, 4557m, 27m, 611m, 320m),
        new(2018, 5166m, 807m, 16m, 3943m, 29m, 422m, 132m),
        new(2017, 4552m, 719m, 16m, 3440m, 31m, 394m, 130m),
        new(2016, 4223m, 645m, 15m, 2877m, 30m, 595m, 477m),
        new(2015, 4170m, 511m, 12m, 2716m, 25m, 414m, 254m)
    ];

    public IReadOnlyList<ReportedFigureRow> RoceCheckFigures { get; } =
    [
        new("合併總資產（年報）", "9,131.64", "10,057.26", "2025-26 年報合併資產負債表"),
        new("合併流動負債（年報）", "2,379.71", "2,565.88", "同上"),
        new("資本投入＝總資產−流動負債", "6,751.93", "7,491.38", "由上面兩列相減得到"),
        new("稅前利益（年報）", "1,568.47", "1,488.10", "2025-26 年報合併損益表"),
        new("財務成本（年報）", "63.27", "57.57", "同上"),
        new("Operating Profit（彙整站）", "1,856", "1,833", "Screener 合併損益表"),
        new("公布的 ROCE（彙整站）", "25%", "22%", "Screener 比率表"),
        new("核對①：Operating Profit ÷ 資本投入", "27.5%", "24.5%", "算術核對值，不是公布值"),
        new("核對②：（稅前利益＋財務成本）÷ 資本投入", "24.2%", "20.6%", "算術核對值，不是公布值")
    ];

    public IReadOnlyList<BookPrincipleCheckRow> BookPrincipleChecks { get; } =
    [
        new(
            "先避開重大風險",
            "年報治理與風險章節、董事名單、借款與財務成本、商譽、BSE 公告",
            "部分可驗證",
            "2026-03-31 合併有息借款 142.24（非流動 15.71＋流動 126.53）、租賃負債 492.89、財務成本 57.57、稅前利益 1,488.10、商譽 373.84（₹ Cr）。誠信紀錄與關係人交易尚未逐年查完，列待查。"),
        new(
            "聚焦高資本報酬企業",
            "2015–2026 年公布 ROCE",
            "可驗證",
            "公布值 22%–31%，12 年平均 26.8%、中位 27%；口徑限制見「ROCE 口徑核對」。"),
        new(
            "重視企業品質與資本配置",
            "營業利益率、營收與資產規模、現金流、股利紀錄",
            "部分可驗證",
            "2025-26 營業利益率 15%（12 年區間 12%–17%），股利發放率 31%–41%；公開整理另列 2008 Bolix、2013 Sherwin-Williams 印度裝飾漆、2017 Saboo Coatings 等收購，整合結果需另查。"),
        new(
            "價格與安全邊際",
            "公開股價與估值；基金成本未公開",
            "無法驗證",
            "Nalanda 2009 年入股的成交價與持倉成本未見公開文件，無法從持股申報回推安全邊際。"),
        new(
            "懶得賣（長期持有）",
            "2009 年入股後的年報與季度持股揭露",
            "部分可驗證",
            "2009 年報導持股 3.7%、公司擬配售使其增至約 5.8%；2026-09 仍持 30,159,374 股（2.59%）。期間 2018、2019、2023、2024、2026 年有減少，公開文件未載原因。")
    ];

    public IReadOnlyList<MajorRiskCheckRow> MajorRiskChecks { get; } =
    [
        new(
            "不誠信的經營者",
            "本次查證的年報與 BSE 公告中，未見重大治理處分或舞弊的公開紀錄。",
            "未見不等於沒有；董事與關係人交易附註未逐年查完。"),
        new(
            "主要依賴翻轉承諾",
            "12 年營業利益率介於 12%–17%，未見長期低迷後靠翻轉敘事支撐的公開財務型態。",
            "已用公開財務數據檢視。"),
        new(
            "高負債與槓桿依賴",
            "2026-03-31 有息借款 142.24、股東權益 6,929.90，利息保障約 26.9 倍（(稅前利益＋財務成本)÷財務成本）。",
            "年度合併數字已核對；到期結構未查。"),
        new(
            "連續併購者",
            "2026-03-31 商譽 373.84；2024-25 現金流列「Acquisition of subsidiary」淨額 7.62。",
            "公開整理另列 2008、2013、2017 年多起收購；逐年清單與併購後報酬未查完。"),
        new(
            "競爭結構尚未明朗",
            "2025-26 年報提到新進者進入，以及 Akzo Nobel 業務被其中一名新進者收購。",
            "只看年報敘述；市佔與價格競爭的獨立數據未查。"),
        new(
            "所有者與一般股東利益未對齊",
            "2026-09 發起人持股 74.98%；2026-03-31 投資合資企業 235.38。",
            "母子公司、合資與關係人交易對一般股東的影響未查。")
    ];

    public IReadOnlyList<DisclosureVisibilityRow> DisclosureVisibility { get; } =
    [
        new(
            "首次買入（2009）",
            "有公開報導與年報股東名冊，未見買入理由原文",
            "VCCircle 2009-08-14 報導：2009-06-30 持股 3.7%，公司將以優先配售發行最多 720 萬股（面值 ₹2），增持後約 5.8%。2012-13 年報列 2012-03-31 持 19,277,648 股（5.57%）。"),
        new(
            "後續加碼",
            "2016-03 起的季度揭露中，沒有與送股無關的股數增加",
            "股數只在 2016-09 與 2023-09 兩季增加，倍數 1.4 與 1.2，與 2:5（2016-07-15 除權）、1:5（2023-09-22 除權）送股完全吻合；送股不改變持股比率。"),
        new(
            "減碼",
            "可看到季度股數減少；只有 2024-12 有 BSE 申報原文",
            "2018、2019、2023、2024、2026 年有減少季；2024-12 申報載 2024-12-02 賣出 2,000,000 股（該季合計少 8,719,021 股）。其餘僅見於彙整資料，理由未公開。"),
        new(
            "董事席次",
            "年報可查",
            "Pulak Chandan Prasad 自 2009-11-13 起擔任董事（2012-13 年報）；2025-26 年報董事名單未列其名，離任時間未在本次來源查到。"),
        new(
            "完整投資流程",
            "僅能部分推估",
            "公開資料可核對持股與財務結果，不足以還原內部決策流程。")
    ];
}

public sealed record AnnualReportHoldingRow(
    string AsOf,
    decimal Shares,
    decimal HoldingPercent,
    string Note);

public sealed record NalandaHoldingPoint(
    string Quarter,
    decimal Shares,
    decimal HoldingPercent,
    string Note);

public sealed record RoceHistoryPoint(int FiscalYear, decimal RocePercent);

public sealed record RoceResearchRow(
    int FiscalYear,
    decimal Revenue,
    decimal OperatingProfit,
    decimal OperatingProfitMarginPercent,
    decimal TotalAssets,
    decimal RocePercent,
    decimal Cfo,
    decimal Fcf);

public sealed record ReportedFigureRow(
    string Item,
    string Fy2025,
    string Fy2026,
    string Note);

public sealed record BookPrincipleCheckRow(
    string Principle,
    string PublicEvidence,
    string VerificationLevel,
    string Note);

public sealed record MajorRiskCheckRow(
    string Category,
    string PublicFacts,
    string VerificationStatus);

public sealed record DisclosureVisibilityRow(
    string Topic,
    string Visibility,
    string Note);
