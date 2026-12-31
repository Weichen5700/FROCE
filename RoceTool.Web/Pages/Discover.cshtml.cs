using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoceTool.Core;
using RoceTool.Infrastructure;

namespace RoceTool.Web.Pages;

public sealed class DiscoverModel(IStockAnalysisService service, IWebHostEnvironment env, RoceDbContext db) : PageModel
{
    [BindProperty] public string? TargetsInput { get; set; }
    [BindProperty] public decimal MinRoce { get; set; } = 20m;
    [BindProperty] public decimal? MinScore { get; set; }

    public DateTime? LastComparedAt { get; private set; }
    public ExternalTargetVerificationResult? Result { get; private set; }
    public IReadOnlyList<ExternalTargetVerificationItem> Items { get; private set; } = [];
    public IReadOnlyList<ExternalTarget> UnmatchedTargets { get; private set; } = [];
    public HashSet<string> WatchedStockNos { get; private set; } = [];
    private string DataDirectory => Path.Combine(env.ContentRootPath, "App_Data");

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var settings = ExternalTargetStateFile.Load(DataDirectory);
        MinRoce = settings.MinRoce;
        MinScore = settings.MinScore;
        TargetsInput = string.Join("\n", settings.Targets.Select(t =>
            string.IsNullOrEmpty(t.Note) && string.IsNullOrEmpty(t.Source)
                ? t.StockNo : $"{t.StockNo},{t.Source},{t.Note}"));
        LastComparedAt = settings.LastVerifiedAt;

        if (LastComparedAt is not null && settings.Targets.Count > 0)
            await LoadComparisonAsync(settings, cancellationToken);
    }

    public IActionResult OnPostSave() => SaveList(compare: false);

    public IActionResult OnPostVerify() => SaveList(compare: true);

    public async Task<IActionResult> OnPostWatchAsync(string? stockNo, CancellationToken cancellationToken)
    {
        var settings = ExternalTargetStateFile.Load(DataDirectory);
        if (stockNo is null || !settings.Targets.Any(x => x.StockNo == stockNo)
            || !await db.Stocks.AnyAsync(x => x.StockNo == stockNo, cancellationToken))
            TempData["Error"] = "本機公司清單找不到這筆標的，請重新比對。";
        else
        {
            await service.AddWatchlistAsync(stockNo, cancellationToken);
            TempData["Message"] = $"{stockNo} 已加入觀察清單。";
        }
        return RedirectToComparison();
    }

    private IActionResult SaveList(bool compare)
    {
        if (MinRoce is < 0 or > 1000 || MinScore is < 0 or > 100)
            ModelState.AddModelError(string.Empty, "請確認 ROCE 與品質分數的門檻。");
        if (!ModelState.IsValid) return Page();

        var targets = ParseTargetsInput(TargetsInput);
        try
        {
            ExternalTargetStateFile.Save(DataDirectory, new ExternalTargetSettings
            {
                MinRoce = MinRoce,
                MinScore = MinScore,
                Targets = targets,
                LastVerifiedAt = compare && targets.Count > 0 ? DateTime.UtcNow : null
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ModelState.AddModelError(string.Empty, "無法儲存名單。請確認本機資料目錄可以寫入。");
            return Page();
        }

        if (compare && targets.Count > 0) return RedirectToComparison();
        TempData["Message"] = $"名單已儲存，共 {targets.Count} 筆。";
        return RedirectToPage();
    }

    private IActionResult RedirectToComparison() =>
        RedirectToPage("/Discover", pageHandler: null, routeValues: null, fragment: "comparison-results");

    private async Task LoadComparisonAsync(ExternalTargetSettings settings, CancellationToken cancellationToken)
    {
        Result = await service.VerifyExternalTargetsAsync(settings, cancellationToken);
        Items = Result.Items.OrderByDescending(x => x.MeetsRoceCriteria && x.MeetsScoreCriteria)
            .ThenByDescending(x => x.AnnualRoce).ToArray();
        var matched = Items.Select(x => x.Stock.StockNo).ToHashSet(StringComparer.Ordinal);
        UnmatchedTargets = settings.Targets.Where(x => !matched.Contains(x.StockNo)).ToArray();
        var stockNos = matched.ToArray();
        var watched = await db.Watchlist.AsNoTracking().Where(x => stockNos.Contains(x.StockNo))
            .Select(x => x.StockNo).ToListAsync(cancellationToken);
        WatchedStockNos = watched.ToHashSet(StringComparer.Ordinal);
    }

    private static List<ExternalTarget> ParseTargetsInput(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return [];
        var targets = new List<ExternalTarget>();
        foreach (var line in input.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split([',', '，'], 3, StringSplitOptions.TrimEntries);
            if (string.IsNullOrWhiteSpace(parts[0])) continue;
            targets.Add(new ExternalTarget
            {
                StockNo = parts[0].ToUpperInvariant(),
                Source = parts.Length > 1 ? parts[1] : "",
                Note = parts.Length > 2 ? parts[2] : ""
            });
        }
        return targets;
    }
}
