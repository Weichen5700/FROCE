using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoceTool.Infrastructure;

namespace RoceTool.Web.Pages;

public sealed partial class ResearchQueueModel(RoceDbContext db, IWebHostEnvironment env) : PageModel
{
    private static readonly IReadOnlyDictionary<string, string> MarketLabels = new Dictionary<string, string>
    {
        ["TW"] = "台股",
        ["US"] = "美股",
        ["OTHER"] = "其他市場"
    };

    [BindProperty] public EntryInput Form { get; set; } = new();

    public ResearchQueueState Queue { get; private set; } = new();
    public HashSet<string> LinkedStockNos { get; private set; } = [];
    public IReadOnlyDictionary<string, string> Markets => MarketLabels;
    public IReadOnlyList<string> Statuses => ResearchQueueStatuses.All;
    private string DataDirectory => Path.Combine(env.ContentRootPath, "App_Data");

    public async Task OnGetAsync(string? stockNo, CancellationToken cancellationToken)
    {
        Form.StockNo = stockNo?.Trim().ToUpperInvariant();
        if (Form.StockNo is { } symbol && SymbolPattern().IsMatch(symbol))
        {
            Form.CompanyName = await db.Stocks.AsNoTracking().Where(x => x.StockNo == symbol)
                .Select(x => x.Name).FirstOrDefaultAsync(cancellationToken);
            if (Form.CompanyName is null && char.IsAsciiLetter(symbol[0])) Form.Market = "US";
        }
        await LoadQueueAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken)
    {
        var symbol = Form.StockNo?.Trim().ToUpperInvariant() ?? "";
        var market = Form.Market ?? "";
        var name = Form.CompanyName?.Trim() ?? "";
        var reason = Form.Reason?.Trim() ?? "";
        var tradingNote = Form.TradingNote?.Trim() ?? "";

        if (!MarketLabels.ContainsKey(market)) ModelState.AddModelError("Form.Market", "請選擇交易市場。");
        if (!SymbolPattern().IsMatch(symbol)) ModelState.AddModelError("Form.StockNo", "請輸入 1 至 20 位股票代號，可含英數字、點或連字號。");
        if (name.Length > 100) ModelState.AddModelError("Form.CompanyName", "標的名稱最多 100 字。");
        if (reason.Length is < 1 or > 500) ModelState.AddModelError("Form.Reason", "請填寫研究理由，最多 500 字。");
        if (tradingNote.Length > 500) ModelState.AddModelError("Form.TradingNote", "交易管道與備註最多 500 字。");

        if (!ModelState.IsValid)
        {
            await LoadQueueAsync(cancellationToken);
            return Page();
        }

        if (market == "TW" && name.Length == 0)
            name = await db.Stocks.AsNoTracking().Where(x => x.StockNo == symbol)
                .Select(x => x.Name).FirstOrDefaultAsync(cancellationToken) ?? "";

        var saved = ResearchQueueStateFile.TryUpdate(DataDirectory, state =>
        {
            var entry = state.Entries.Find(x => x.Market == market && x.StockNo == symbol);
            if (entry is null)
            {
                entry = new ResearchQueueEntry { Market = market, StockNo = symbol };
                state.Entries.Add(entry);
            }
            entry.CompanyName = name;
            entry.Reason = reason;
            entry.TradingNote = tradingNote;
            entry.NextReviewOn = Form.NextReviewOn;
            entry.UpdatedAt = DateTime.UtcNow;
            return true;
        }, out var error);

        if (!saved)
        {
            ModelState.AddModelError(string.Empty, error!);
            await LoadQueueAsync(cancellationToken);
            return Page();
        }
        TempData["Message"] = $"{MarketLabels[market]} {symbol} 的研究紀錄已儲存。";
        return RedirectToPage();
    }

    public IActionResult OnPostUpdate(string? market, string? stockNo, string? companyName, string? reason,
        string? tradingNote, DateOnly? nextReviewOn, string? status)
    {
        companyName = companyName?.Trim() ?? "";
        reason = reason?.Trim() ?? "";
        tradingNote = tradingNote?.Trim() ?? "";
        if (!ModelState.IsValid || market is null || !MarketLabels.ContainsKey(market) || stockNo is null || !SymbolPattern().IsMatch(stockNo)
            || companyName.Length > 100 || reason.Length is < 1 or > 500 || tradingNote.Length > 500
            || status is null || !Statuses.Contains(status))
        {
            TempData["Error"] = "更新失敗。請確認標的、研究理由、交易備註與狀態。";
            return RedirectToPage();
        }

        var saved = ResearchQueueStateFile.TryUpdate(DataDirectory, state =>
        {
            var entry = state.Entries.Find(x => x.Market == market && x.StockNo == stockNo);
            if (entry is null) return false;
            entry.CompanyName = companyName;
            entry.Reason = reason;
            entry.TradingNote = tradingNote;
            entry.NextReviewOn = nextReviewOn;
            entry.Status = status;
            entry.UpdatedAt = DateTime.UtcNow;
            return true;
        }, out var error);
        TempData[saved ? "Message" : "Error"] = saved ? $"{MarketLabels[market]} {stockNo} 的研究紀錄已更新。" : error;
        return RedirectToPage();
    }

    private async Task LoadQueueAsync(CancellationToken cancellationToken)
    {
        Queue = ResearchQueueStateFile.Load(DataDirectory);
        var codes = Queue.Entries.Where(x => x.Market == "TW").Select(x => x.StockNo).Distinct().ToArray();
        if (codes.Length == 0) return;
        LinkedStockNos = (await db.Stocks.AsNoTracking().Where(x => codes.Contains(x.StockNo))
            .Select(x => x.StockNo).ToListAsync(cancellationToken)).ToHashSet(StringComparer.Ordinal);
    }

    [GeneratedRegex(@"\A[A-Z0-9][A-Z0-9.-]{0,19}\z", RegexOptions.CultureInvariant)]
    private static partial Regex SymbolPattern();

    public sealed class EntryInput
    {
        public string? Market { get; set; } = "TW";
        public string? StockNo { get; set; }
        public string? CompanyName { get; set; }
        public string? Reason { get; set; }
        public string? TradingNote { get; set; }
        public DateOnly? NextReviewOn { get; set; }
    }
}
