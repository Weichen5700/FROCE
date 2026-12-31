using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using RoceTool.Core;

namespace RoceTool.Web;

public sealed class TwelveDataEarningsProvider(HttpClient client, IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    private string? ApiKey => configuration["ForwardValuation:TwelveDataApiKey"]?.Trim();
    public bool IsConfigured => !string.IsNullOrEmpty(ApiKey);

    public async Task<(ForwardEpsEstimate? Estimate, string? Error)> FetchAsync(
        Stock stock, int fiscalYear, CancellationToken cancellationToken)
    {
        var apiKey = ApiKey;
        if (string.IsNullOrEmpty(apiKey)) return (null, "尚未設定 Twelve Data API 金鑰。");

        var market = stock.Market == MarketKind.Otc ? "ROCO" : "XTAI";
        using var request = new HttpRequestMessage(HttpMethod.Get,
            $"earnings_estimate?symbol={Uri.EscapeDataString(stock.StockNo)}&mic_code={market}");
        request.Headers.Authorization = new AuthenticationHeaderValue("apikey", apiKey);

        try
        {
            using var response = await client.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode) return (null, LookupError((int)response.StatusCode, fiscalYear));

            var data = await response.Content.ReadFromJsonAsync<EstimateResponse>(JsonOptions, cancellationToken);
            if (data?.Status == "error") return (null, LookupError(data.Code, fiscalYear));
            if (data is null) return (null, "資料來源回傳空白內容。");
            if ((data.Meta?.Currency is string currency && currency != "TWD") ||
                (data.Meta?.Symbol is string symbol && !stock.StockNo.Equals(symbol, StringComparison.OrdinalIgnoreCase)) ||
                (data.Meta?.MicCode is string mic && market != mic))
                return (null, "資料來源回傳的股票、市場或幣別與這筆行情不符。");

            var row = data.EarningsEstimate?.FirstOrDefault(x =>
                x.Period is "current_year" or "next_year" &&
                DateOnly.TryParseExact(x.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate) &&
                endDate.Year == fiscalYear);
            if (row?.AvgEstimate is not decimal average || row.NumberOfAnalysts is <= 0)
                return (null, LookupError(404, fiscalYear));
            if (row.LowEstimate > average || row.HighEstimate < average)
                return (null, "資料來源回傳的 EPS 高低值與平均值順序不一致。");

            return (new ForwardEpsEstimate
            {
                StockNo = stock.StockNo,
                FiscalYear = fiscalYear,
                LowEps = row.LowEstimate,
                AverageEps = average,
                HighEps = row.HighEstimate,
                AnalystCount = row.NumberOfAnalysts,
                Reference = "Twelve Data",
                CapturedAt = DateTimeOffset.UtcNow
            }, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return (null, "查詢市場共識逾時。");
        }
        catch (HttpRequestException)
        {
            return (null, "目前無法連線至市場資料來源。");
        }
        catch (JsonException)
        {
            return (null, "無法讀取市場資料來源回傳的格式。");
        }
    }

    private static string LookupError(int? code, int fiscalYear) => code switch
    {
        401 or 403 => "Twelve Data API 金鑰或方案權限無法查詢 EPS 預估。",
        404 => $"Twelve Data 查不到 {fiscalYear} 年度 EPS 預估。",
        429 => "Twelve Data 查詢額度已達上限。",
        _ => "市場資料來源目前無法完成查詢。"
    };

    private sealed record EstimateResponse(string? Status, int? Code, EstimateMetadata? Meta, List<EstimateRow>? EarningsEstimate);
    private sealed record EstimateMetadata(string? Currency, string? Symbol, string? MicCode);
    private sealed record EstimateRow(string? Date, string? Period, decimal? AvgEstimate, decimal? LowEstimate,
        decimal? HighEstimate, int? NumberOfAnalysts);
}
