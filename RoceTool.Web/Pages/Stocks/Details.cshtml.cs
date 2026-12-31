using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RoceTool.Core;
using RoceTool.Infrastructure;

namespace RoceTool.Web.Pages.Stocks;

public sealed class DetailsModel(IStockAnalysisService service, IOfficialDataProvider officialData,
    ForwardEpsEstimateStore forwardStore, TwelveDataEarningsProvider forwardProvider) : PageModel
{
    [BindProperty(SupportsGet = true)] public string StockNo { get; set; } = "";
    [BindProperty(SupportsGet = true)] public int? Year { get; set; }
    [BindProperty(SupportsGet = true)] public bool MarketView { get; set; }
    [BindProperty(SupportsGet = true)] public string? FinanceQuery { get; set; }
    [BindProperty(SupportsGet = true)] public string? FinanceSort { get; set; }
    [BindProperty(SupportsGet = true)] public string? FinanceDirection { get; set; }
    [BindProperty(SupportsGet = true)] public bool FinanceOnlyTarget { get; set; }
    [BindProperty(SupportsGet = true)] public string? FinanceIndustry { get; set; }
    [BindProperty(SupportsGet = true)] public int? FinanceScenarioYear { get; set; }
    [BindProperty(SupportsGet = true)] public decimal FinanceScenarioChange { get; set; }
    [BindProperty(SupportsGet = true)] public decimal FinanceTargetYield { get; set; } = 5m;
    [BindProperty] public ForwardEstimateInput ForwardInput { get; set; } = new();
    public StockAnalysis Analysis { get; private set; } = null!;
    public IReadOnlyList<MovingAverage> MovingAverages { get; private set; } = [];
    public IReadOnlyDictionary<int, AnnualPriceReference> AnnualPriceReferences { get; private set; } =
        new Dictionary<int, AnnualPriceReference>();
    public IReadOnlyList<FinancialRiskSignal> RiskSignals { get; private set; } = [];
    public bool NeedsFinancialRefresh { get; private set; }
    public int ForwardFiscalYear { get; } = ToTaipeiTime(DateTimeOffset.UtcNow).Year + 1;
    public bool ForwardProviderConfigured => forwardProvider.IsConfigured;
    public ForwardEpsEstimate? ForwardEstimate { get; private set; }
    public decimal? ForwardPeLimit { get; private set; }
    public ForwardValuation ForwardValues => ForwardValuation.Calculate(Analysis.Stock.ClosePrice, ForwardEstimate, ForwardPeLimit);
    public string? ForwardFeedback { get; private set; }
    public bool HasForwardFormErrors { get; private set; }
    public object StockPageRouteValues => new { stockNo = StockNo, year = Year, marketView = MarketView, financeQuery = FinanceQuery,
        financeSort = FinanceSort, financeDirection = FinanceDirection, financeOnlyTarget = FinanceOnlyTarget, financeIndustry = FinanceIndustry,
        financeScenarioYear = FinanceScenarioYear, financeScenarioChange = FinanceScenarioChange, financeTargetYield = FinanceTargetYield };

    public Task<IActionResult> OnGetAsync(CancellationToken cancellationToken) => LoadPageAsync(true, cancellationToken);

    private async Task<IActionResult> LoadPageAsync(bool populateForwardInput, CancellationToken cancellationToken)
    {
        await service.EnsureCatalogAsync(cancellationToken: cancellationToken);
        var analysis = await service.GetAnalysisAsync(StockNo, Year, cancellationToken);
        if (analysis is null) return NotFound();
        if (!MarketView && analysis.Stock.StatementKind == StatementKind.Financial &&
            analysis.Stock.IsSupported && analysis.Stock.IndustryCode == "17")
            return RedirectToPage("/Finance/Details", new { stockNo = StockNo, year = Year });
        var trailingFourEps = analysis.LatestQuarter is not null
            ? QuarterlyEpsCalculator.CalculateTrailingFour(analysis.QuarterHistory.Concat(analysis.AnnualHistory))
            : null;
        NeedsFinancialRefresh = analysis.Stock.StatementKind == StatementKind.General &&
            (analysis.AnnualHistory.Count == 0 || analysis.SelectedAnnual?.InterestIncome is null ||
             analysis.SelectedAnnual?.OperatingCashFlow is null || analysis.SelectedAnnual?.CapexPpe is null ||
             analysis.LatestQuarter?.InterestIncome is null || (analysis.LatestQuarter is not null && trailingFourEps?.IsComplete != true));
        if (analysis.Stock.StatementKind == StatementKind.General)
            RiskSignals = FinancialRiskReview.Assess(analysis.AnnualHistory);
        Analysis = analysis;
        MovingAverages = MovingAverageCalculator.Calculate([]);
        var estimates = await forwardStore.GetAsync(analysis.Stock.StockNo, ForwardFiscalYear, cancellationToken);
        var manual = estimates.SingleOrDefault(x => x.IsManual);
        ForwardEstimate = manual?.AverageEps is not null ? manual : estimates.SingleOrDefault(x => !x.IsManual);
        ForwardPeLimit = manual?.PeLimit;
        ForwardFeedback = TempData["ForwardFeedback"] as string;
        if (populateForwardInput)
        {
            ForwardInput = new ForwardEstimateInput
            {
                FiscalYear = ForwardFiscalYear,
                LowEps = manual?.LowEps,
                AverageEps = manual?.AverageEps,
                HighEps = manual?.HighEps,
                AnalystCount = manual?.AnalystCount,
                PeLimit = manual?.PeLimit,
                Reference = manual?.Reference
            };
        }
        return Page();
    }

    public async Task<IActionResult> OnPostQueryForwardAsync(CancellationToken cancellationToken)
    {
        var page = await LoadPageAsync(false, cancellationToken);
        if (page is not PageResult) return page;
        if (ForwardInput.FiscalYear != ForwardFiscalYear)
        {
            TempData["ForwardFeedback"] = "預估年度已切換，請重新查詢。";
            return RedirectToPage(null, null, StockPageRouteValues, "forward-valuation");
        }

        var (estimate, error) = await forwardProvider.FetchAsync(Analysis.Stock, ForwardFiscalYear, cancellationToken);
        if (estimate is not null)
        {
            await forwardStore.SaveAsync(estimate, cancellationToken);
            TempData["ForwardFeedback"] = ForwardEstimate?.IsManual == true
                ? "已儲存最新市場共識。目前使用手動 EPS，清空手填 EPS 並儲存即可改用市場共識。"
                : $"已更新 {ForwardFiscalYear} 年市場共識。";
        }
        else
        {
            TempData["ForwardFeedback"] = ForwardEstimate is null ? error : $"{error} 目前顯示已儲存的資料。";
        }
        return RedirectToPage(null, null, StockPageRouteValues, "forward-valuation");
    }

    public async Task<IActionResult> OnPostSaveForwardAsync(CancellationToken cancellationToken)
    {
        var page = await LoadPageAsync(false, cancellationToken);
        if (page is not PageResult) return page;
        var input = ForwardInput;
        if (input.FiscalYear != ForwardFiscalYear)
        {
            TempData["ForwardFeedback"] = "預估年度已切換，請確認年度後重新輸入。";
            return RedirectToPage(null, null, StockPageRouteValues, "forward-valuation");
        }

        if (input.AverageEps is null && (input.LowEps is not null || input.HighEps is not null || input.AnalystCount is not null))
            ModelState.AddModelError("ForwardInput.AverageEps", "填寫低值、高值或分析師人數時，請同時填寫平均 EPS。");
        if (input.LowEps > input.AverageEps || input.HighEps < input.AverageEps)
            ModelState.AddModelError("ForwardInput.AverageEps", "EPS 順序須為低值 ≤ 平均值 ≤ 高值。");
        if (input.PeLimit is <= 0)
            ModelState.AddModelError("ForwardInput.PeLimit", "可接受本益比上限須大於零。");
        if (!ModelState.IsValid)
        {
            HasForwardFormErrors = true;
            return page;
        }

        await forwardStore.SaveAsync(new ForwardEpsEstimate
        {
            StockNo = Analysis.Stock.StockNo,
            FiscalYear = ForwardFiscalYear,
            IsManual = true,
            LowEps = input.LowEps,
            AverageEps = input.AverageEps,
            HighEps = input.HighEps,
            AnalystCount = input.AnalystCount,
            PeLimit = input.PeLimit,
            Reference = input.AverageEps is null ? "" : input.Reference?.Trim() ?? "",
            CapturedAt = DateTimeOffset.UtcNow
        }, cancellationToken);
        TempData["ForwardFeedback"] = "已儲存估值設定。";
        return RedirectToPage(null, null, StockPageRouteValues, "forward-valuation");
    }

    public async Task<IActionResult> OnPostRefreshAsync(CancellationToken cancellationToken)
    {
        var result = await service.RefreshStockAsync(StockNo, true, cancellationToken);
        var message = result.Message;
        if (result.Success)
        {
            var analysis = await service.GetAnalysisAsync(StockNo, Year, cancellationToken);
            if (analysis is not null)
            {
                var dailyPrices = await officialData.FetchDailyClosingPricesAsync(analysis.Stock.StockNo, analysis.Stock.Market,
                    force: true, cancellationToken: cancellationToken);
                message += dailyPrices.Count > 0 ? " 技術均線已更新。" : " 但暫時未取得歷史日線。";

                var annualPrices = await officialData.FetchAnnualClosingPricesAsync(
                    analysis.Stock.StockNo,
                    analysis.Stock.Market,
                    analysis.AnnualHistory.Select(x => x.FiscalYear),
                    force: true,
                    cancellationToken: cancellationToken);
                message += annualPrices.Any(x => x.Close is not null)
                    ? " 年度末收盤價參考已更新。"
                    : " 但暫時未取得年度收盤價參考。";
            }
        }
        TempData[result.Success ? "Message" : "Error"] = message;
        return RedirectToPage(StockPageRouteValues);
    }

    public async Task<IActionResult> OnPostAddAsync(CancellationToken cancellationToken)
    {
        await service.AddWatchlistAsync(StockNo, cancellationToken);
        TempData["Message"] = $"{StockNo} 已加入觀察清單。";
        return RedirectToPage(StockPageRouteValues);
    }

    public static string Money(decimal? value) => value is null ? "—" : $"{value.Value / 100000m:N1} 億";
    public static string Price(decimal? value) => value is null ? "—" : $"{value.Value:N2} 元";
    public static string PerShare(decimal? value) => value is null ? "—" : $"{value.Value:N2} 元";
    public static string Shares(decimal? value) => value is null ? "—" : $"{value.Value / 1000000m:N1} 百萬股";
    public static string Signed(decimal? value) => value is null ? "—" : value.Value.ToString("+0.00;-0.00;0.00");
    public static string Volume(long? value) => value is null ? "—" : $"{value.Value:N0} 股";
    public static DateTimeOffset ToTaipeiTime(DateTimeOffset value) => value.ToOffset(TimeSpan.FromHours(8));
    public static string AnnualPriceTooltip(AnnualPriceReference? reference, decimal? eps) =>
        reference?.Close is decimal close && reference.TradingDate is DateOnly date
            ? eps is decimal epsValue && epsValue != 0
                ? $"年度末收盤價：{close:N2} 元（交易日 {date:yyyy-MM-dd}）\nEPS：{epsValue:N2} 元\n本益比：{close / epsValue:N2} 倍"
                : $"年度末收盤價：{close:N2} 元（交易日 {date:yyyy-MM-dd}）\nEPS：{(eps is null ? "無資料" : "0.00 元")}\n本益比：無法計算"
            : "年度股價參考：尚無官方收盤資料";
    public static decimal? Median(IEnumerable<decimal?> values)
    {
        var ordered = values.Where(x => x is not null).Select(x => x!.Value).OrderBy(x => x).ToList();
        if (ordered.Count == 0) return null;
        var middle = ordered.Count / 2;
        return ordered.Count % 2 == 1 ? ordered[middle] : (ordered[middle - 1] + ordered[middle]) / 2m;
    }
}

public sealed class ForwardEstimateInput
{
    public int FiscalYear { get; set; }
    public decimal? LowEps { get; set; }
    public decimal? AverageEps { get; set; }
    public decimal? HighEps { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "分析師人數須為正整數。")] public int? AnalystCount { get; set; }
    public decimal? PeLimit { get; set; }
    [StringLength(200, ErrorMessage = "資料來源最多 200 字。")] public string? Reference { get; set; }
}
