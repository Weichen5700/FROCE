using System.Text.Json;
using System.Text.RegularExpressions;
using RoceTool.Core;

namespace RoceTool.Web;

// Packaged public research is independent of the user's financial database.
public sealed class BankResearchStore
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
    public IReadOnlyList<BankResearchProfile> Banks { get; private set; } = [];
    public BankResearchDocument? Ranking { get; private set; }
    public DateOnly? VerifiedOn { get; private set; }
    public string? Error { get; private set; }
    public string? CapitalError { get; private set; }

    public BankResearchStore(ILogger<BankResearchStore> logger)
        : this(Path.Combine(AppContext.BaseDirectory, "BankResearchData"), logger) { }

    public BankResearchStore(string directory, ILogger<BankResearchStore> logger)
    {
        BankResearchDocument operating;
        try
        {
            operating = Parse(File.ReadAllText(Path.Combine(directory, "bank-operating-data.json")), requireRanking: true);
            Ranking = operating;
            VerifiedOn = operating.VerifiedOn;
            Banks = operating.Banks.OrderBy(x => x.AssetRank).Select(x => new BankResearchProfile(x, [])).ToArray();
        }
        catch (Exception ex) when (IsDataError(ex))
        {
            logger.LogError(ex, "銀行營運研究資料載入失敗。");
            Error = "銀行研究資料檔缺漏或口徑檢查未通過，請檢查發行檔 BankResearchData。原有金融財報與股利仍可查看。";
            return;
        }

        try
        {
            var capital = Parse(File.ReadAllText(Path.Combine(directory, "bank-capital-data.json")), requireRanking: false);
            if (capital.Banks.Any(x => operating.Banks.All(bank => bank.BankCode != x.BankCode)))
                throw new InvalidDataException("資本資料含排名名單以外的銀行。");
            if (capital.Banks.Any(x => operating.Banks.Single(bank => bank.BankCode == x.BankCode).Name != x.Name))
                throw new InvalidDataException("資本資料的銀行主體與排名名單不一致。");
            var byBank = capital.Banks.ToDictionary(x => x.BankCode);
            Banks = Banks.Select(x => x with
            {
                CapitalObservations = byBank.TryGetValue(x.Bank.BankCode, out var entry) ? entry.Observations : []
            }).ToArray();
            VerifiedOn = capital.VerifiedOn < operating.VerifiedOn ? capital.VerifiedOn : operating.VerifiedOn;
        }
        catch (Exception ex) when (IsDataError(ex))
        {
            logger.LogError(ex, "銀行資本研究資料載入失敗，營運資料保留。");
            CapitalError = "資本金額／RWA 資料檔缺漏或檢查未通過；保留營運資料及已收錄比率，不推估缺少的金額。";
        }
    }

    public static BankResearchDocument Parse(string json, bool requireRanking)
    {
        var document = JsonSerializer.Deserialize<BankResearchDocument>(json, Options)
            ?? throw new InvalidDataException("銀行研究資料不可為空。");
        var today = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(8));
        if (document.SchemaVersion != 1 || document.VerifiedOn == default || document.VerifiedOn > today ||
            document.Banks is null || document.Banks.Count == 0)
            throw new InvalidDataException("銀行資料版本或查核日期無效。");
        if (requireRanking && (document.RankingDate == default || document.RankingDate > document.VerifiedOn ||
            string.IsNullOrWhiteSpace(document.RankingBasis) || document.RankingSource is null ||
            !ValidSource(document.RankingSource.Url) || string.IsNullOrWhiteSpace(document.RankingSource.Name) ||
            string.IsNullOrWhiteSpace(document.RankingSource.Page) || string.IsNullOrWhiteSpace(document.RankingSource.Version) ||
            document.Banks.Count < 8))
            throw new InvalidDataException("缺少八大銀行排名日期、口徑或官方來源。");

        foreach (var bank in document.Banks)
        {
            if (bank is null || !Regex.IsMatch(bank.BankCode ?? "", @"^\d{3}$") || string.IsNullOrWhiteSpace(bank.Name) ||
                bank.StockNo is not null && !Regex.IsMatch(bank.StockNo, @"^\d{4}$") ||
                bank.StockNo is not null && string.IsNullOrWhiteSpace(bank.StockName) || bank.Observations is null)
                throw new InvalidDataException("銀行識別或上市公司映射無效。");
            if (requireRanking && (bank.AssetRank <= 0 || bank.RankAssetsMillion <= 0m || bank.Observations.Count == 0))
                throw new InvalidDataException("銀行排名或營運資料不完整。");
            foreach (var item in bank.Observations)
            {
                if (item is null || !BankAnalysisCalculator.Metrics.TryGetValue(item.MetricId ?? "", out var metric) ||
                    item.Category is not ("business" or "quality" or "capital") ||
                    string.IsNullOrWhiteSpace(item.Metric) || item.Entity != bank.Name ||
                    string.IsNullOrWhiteSpace(item.Basis) || string.IsNullOrWhiteSpace(item.AccountingRegime) ||
                    string.IsNullOrWhiteSpace(item.Meaning) || string.IsNullOrWhiteSpace(item.SourceName) ||
                    string.IsNullOrWhiteSpace(item.SourcePage) || string.IsNullOrWhiteSpace(item.SourceVersion) ||
                    !ValidSource(item.SourceUrl) || !ValidPeriod(item) || item.AsOfDate > document.VerifiedOn ||
                    item.PublishedOn > document.VerifiedOn ||
                    item.Unit != metric.Unit || item.Category != metric.Category || item.PeriodType != metric.PeriodType ||
                    item.Value < 0m && item.MetricId is not ("loan-growth" or "deposit-growth" or "net-income" or "nii" or "fees"))
                    throw new InvalidDataException($"{bank.BankCode} 的銀行指標缺少可核對口徑：{item?.MetricId}");
            }
        }
        if (document.Banks.Select(x => x.BankCode).Distinct().Count() != document.Banks.Count)
            throw new InvalidDataException("銀行代碼重複。");
        if (requireRanking)
        {
            var ranked = document.Banks.OrderBy(x => x.AssetRank).ToArray();
            if (!ranked.Select(x => x.AssetRank).SequenceEqual(Enumerable.Range(1, ranked.Length)) ||
                !ranked.Select(x => x.RankAssetsMillion).SequenceEqual(ranked.Select(x => x.RankAssetsMillion).OrderDescending()))
                throw new InvalidDataException("銀行名次必須連續，且依同一期總資產遞減排列。");
        }
        return document;
    }

    private static bool ValidPeriod(FinanceResearchObservation observation)
    {
        var period = observation.Period;
        if (period is null || !Regex.IsMatch(period, @"^(19|20)\d{2}FY$") ||
            !int.TryParse(period[..4], out var year)) return false;
        return observation.DateBasis == "periodEnd" && observation.AsOfDate == new DateOnly(year, 12, 31);
    }

    private static bool ValidSource(string? url) => Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps && string.IsNullOrEmpty(uri.UserInfo);
    private static bool IsDataError(Exception ex) => ex is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException;
}
