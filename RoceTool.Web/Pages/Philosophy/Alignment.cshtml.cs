using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RoceTool.Web.Pages.Philosophy;

public sealed class AlignmentModel : PageModel
{
    public IReadOnlyList<StrategyAlignmentRow> Rows { get; } =
    [
        new("投資原則與框架", "/Philosophy/Index", "哲學與策略", "確認原則、問題框架與研究方式。", "已上線"),
        new("全站策略呼應檢查", "/Philosophy/Alignment", "策略呼應總覽", "集中檢查網站功能是否對應你的完整流程。", "已上線"),
        new("高品質初篩", "/Screen", "高品質篩選", "先用 ROCE 與品質條件找候選名單。", "已上線"),
        new("單股深挖", "/Stocks/Search", "查詢股票", "檢查單一公司長期 ROCE、現金流與估值資訊。", "已上線"),
        new("追蹤清單", "/Index", "觀察清單", "回看重點標的與最新研究狀態。", "已上線"),
        new("自有持股與候選", "/Discover", "我的持股與關注", "集中管理你自己的持股與關注標的。", "已上線"),
        new("國外／例外標的", "/ResearchQueue", "例外研究", "記錄本機清單外的研究標的與檢視計畫。", "已上線"),
        new("金融類股研究", "/Finance/Banks", "金融專區（銀行）", "補足銀行與金控的獨立研究脈絡。", "已上線"),
        new("口徑與門檻維護", "/Settings", "評分設定", "維持 ROCE 與評分邏輯的一致性。", "已上線"),
        new("資料來源維護", "/Data", "資料管理", "檢查來源、匯入與資料更新。", "已上線"),
        new("國外公開資料驗證", "/Philosophy/NalandaRoce", "Nalanda 公開資訊頁", "對照書本原則與公開揭露可驗證程度。", "已上線")
    ];
}

public sealed record StrategyAlignmentRow(
    string Stage,
    string EntryPage,
    string EntryLabel,
    string Purpose,
    string Status);
