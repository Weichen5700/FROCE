namespace RoceTool.Core;

public sealed class ForwardEpsEstimate
{
    public string StockNo { get; set; } = "";
    public int FiscalYear { get; set; }
    public bool IsManual { get; set; }
    public decimal? LowEps { get; set; }
    public decimal? AverageEps { get; set; }
    public decimal? HighEps { get; set; }
    public int? AnalystCount { get; set; }
    public decimal? PeLimit { get; set; }
    public string Reference { get; set; } = "";
    public DateTimeOffset CapturedAt { get; set; }
}

public sealed record ForwardValuation(decimal? LowEpsPe, decimal? AveragePe, decimal? HighEpsPe, decimal? RequiredEps)
{
    public static ForwardValuation Calculate(decimal? close, ForwardEpsEstimate? estimate, decimal? peLimit) => new(
        Divide(close, estimate?.LowEps),
        Divide(close, estimate?.AverageEps),
        Divide(close, estimate?.HighEps),
        Divide(close, peLimit));

    private static decimal? Divide(decimal? price, decimal? divisor)
    {
        try { return FinancialCalculator.CalculateStaticPe(price, divisor); }
        catch (OverflowException) { return null; }
    }
}
