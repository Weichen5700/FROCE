using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RoceTool.Core;
using RoceTool.Infrastructure;

namespace RoceTool.Web.Pages.Finance;

public sealed class BanksModel(BankResearchStore research, RoceDbContext db) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Bank { get; set; }
    [BindProperty(SupportsGet = true)] public int? Year { get; set; }
    public IReadOnlyList<BankResearchProfile> Banks => research.Banks;
    public BankResearchDocument? Ranking => research.Ranking;
    public DateOnly? VerifiedOn => research.VerifiedOn;
    public string? Error => research.Error;
    public string? CapitalError => research.CapitalError;
    public string? SelectionNotice { get; private set; }
    public BankResearchProfile? Selected { get; private set; }
    public IReadOnlyList<int> ComparisonYears { get; private set; } = [];
    public IReadOnlyList<FinanceAnalysisCard> Cards { get; private set; } = [];
    public IReadOnlyList<FinanceMetricComparison> CapitalComparisons { get; private set; } = [];
    public BankCapitalBridge? Bridge { get; private set; }
    public bool HasListedCompany { get; private set; }

    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        if (research.Error is not null || Banks.Count == 0) return Page();
        Bank ??= Banks[0].Bank.BankCode;
        Selected = Banks.SingleOrDefault(x => x.Bank.BankCode == Bank);
        if (Selected is null) return NotFound();
        var years = Selected.Years.ToArray();
        ComparisonYears = years.Where(year => years.Contains(year - 1)).ToArray();
        var defaultYear = ComparisonYears.DefaultIfEmpty(Ranking!.RankingDate.Year).Max();
        if (Year is not null && !ComparisonYears.Contains(Year.Value) || !ModelState.IsValid)
            SelectionNotice = $"所選年份沒有可比較的前一年，已顯示 {defaultYear} 年；完整原始資料仍列在下方。";
        if (Year is null || !ComparisonYears.Contains(Year.Value)) Year = defaultYear;
        Cards = BankAnalysisCalculator.BuildCards(Selected, Year.Value);
        CapitalComparisons = new[] { "cet1-capital", "tier1-capital", "total-capital", "rwa", "cet1-ratio", "car" }
            .Select(id => BankAnalysisCalculator.Compare(Selected.CapitalObservations, id, Selected.Bank.Name, Year.Value)).ToArray();
        Bridge = BankAnalysisCalculator.CapitalBridge(CapitalComparisons[0], CapitalComparisons[3]);
        HasListedCompany = Selected.Bank.StockNo is string stockNo &&
            await FinancePageData.Companies(db).AnyAsync(x => x.StockNo == stockNo, cancellationToken);
        return Page();
    }

    public static string Value(BankResearchProfile bank, string id, int year)
    {
        var observations = bank.Bank.Observations.Where(x => x.MetricId == id && x.Period == $"{year}FY").ToArray();
        return observations.Length == 1 ? observations[0].Value?.ToString("#,##0.##") ?? "未量化" : "未收錄";
    }

    public static string Signed(decimal? value) => value?.ToString("+0.####;-0.####;0") ?? "—";
}
