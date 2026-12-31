namespace RoceTool.Core;

public sealed class BankResearchDocument
{
    public int SchemaVersion { get; set; }
    public DateOnly VerifiedOn { get; set; }
    public DateOnly RankingDate { get; set; }
    public string RankingBasis { get; set; } = "";
    public BankRankingSource RankingSource { get; set; } = new();
    public List<BankResearchEntry> Banks { get; set; } = [];
}

public sealed class BankRankingSource
{
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    public string Page { get; set; } = "";
    public string Version { get; set; } = "";
}

public sealed class BankResearchEntry
{
    public string BankCode { get; set; } = "";
    public string Name { get; set; } = "";
    public string? StockNo { get; set; }
    public string? StockName { get; set; }
    public int AssetRank { get; set; }
    public decimal RankAssetsMillion { get; set; }
    public List<FinanceResearchObservation> Observations { get; set; } = [];
}

public sealed record BankResearchProfile(BankResearchEntry Bank,
    IReadOnlyList<FinanceResearchObservation> CapitalObservations)
{
    public IEnumerable<FinanceResearchObservation> AllObservations => Bank.Observations.Concat(CapitalObservations);
    public IEnumerable<int> Years => AllObservations.Where(x => x.Period.EndsWith("FY", StringComparison.Ordinal))
        .Select(x => x.AsOfDate?.Year).OfType<int>().Distinct().OrderDescending();
}
