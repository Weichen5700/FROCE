using System.Net;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RoceTool.Core;
using RoceTool.Infrastructure;
using RoceTool.Web;

namespace RoceTool.Tests;

public sealed class ForwardValuationTests
{
    [Fact]
    public void UsesTheSamePriceForEachScenarioAndSkipsNonPositiveEps()
    {
        var estimate = new ForwardEpsEstimate { LowEps = -2m, AverageEps = 20m, HighEps = 25m };
        var result = ForwardValuation.Calculate(400m, estimate, 16m);

        Assert.Null(result.LowEpsPe);
        Assert.Equal(20m, result.AveragePe);
        Assert.Equal(16m, result.HighEpsPe);
        Assert.Equal(25m, result.RequiredEps);
        Assert.Null(ForwardValuation.Calculate(null, estimate, 16m).AveragePe);
    }

    [Fact]
    public async Task AddsTheTableToAnExistingDatabaseAndKeepsManualAndMarketEstimatesIndependent()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var db = new RoceDbContext(new DbContextOptionsBuilder<RoceDbContext>().UseSqlite(connection).Options);
        await DatabaseInitializer.InitializeAsync(db);
        await db.Database.ExecuteSqlRawAsync("DROP TABLE ForwardEpsEstimates");
        db.Stocks.Add(new Stock { StockNo = "2330", Name = "台積電" });
        await db.SaveChangesAsync();
        await DatabaseInitializer.InitializeAsync(db);

        var store = new ForwardEpsEstimateStore(db);
        var market = new ForwardEpsEstimate { StockNo = "2330", FiscalYear = 2027, AverageEps = 140.03m };
        var manual = new ForwardEpsEstimate { StockNo = "2330", FiscalYear = 2027, IsManual = true, AverageEps = 150.07m, PeLimit = 14m };
        await store.SaveAsync(market, default);
        await store.SaveAsync(manual, default);
        market.AverageEps = 145.69m;
        await store.SaveAsync(market, default);

        var estimates = await store.GetAsync("2330", 2027, default);
        Assert.Equal(2, estimates.Count);
        Assert.Equal(145.69m, estimates.Single(x => !x.IsManual).AverageEps);
        Assert.Equal(150.07m, estimates.Single(x => x.IsManual).AverageEps);
        Assert.Equal(14m, estimates.Single(x => x.IsManual).PeLimit);
        Assert.Empty(await store.GetAsync("2330", 2028, default));
        Assert.True(await db.Stocks.AnyAsync(x => x.StockNo == "2330"));
    }

    [Theory]
    [InlineData(2027, true)]
    [InlineData(2028, false)]
    public async Task ReadsOnlyTheRequestedFiscalYearAndNeverSubstitutesAQuarter(int fiscalYear, bool found)
    {
        const string json = """
            {"status":"ok","meta":{"symbol":"2330","currency":"TWD","mic_code":"XTAI"},"earnings_estimate":[
                {"date":"2026-12-31","period":"current_year","avg_estimate":100},
                {"date":"2027-03-31","period":"next_quarter","avg_estimate":30},
                {"date":"2027-12-31","period":"next_year","avg_estimate":149.60,"low_estimate":126.50,"high_estimate":167.13,"number_of_analysts":36}
            ]}
            """;
        using var handler = new TestResponseHandler(json);
        using var client = new HttpClient(handler) { BaseAddress = new Uri("https://api.twelvedata.com/") };
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ForwardValuation:TwelveDataApiKey"] = "test-key"
        }).Build();
        var provider = new TwelveDataEarningsProvider(client, configuration);

        var (estimate, error) = await provider.FetchAsync(new Stock { StockNo = "2330" }, fiscalYear, default);

        if (found)
        {
            Assert.Null(error);
            Assert.Equal(149.60m, estimate?.AverageEps);
            Assert.Equal(36, estimate?.AnalystCount);
        }
        else
        {
            Assert.Null(estimate);
            Assert.Contains("查不到", error);
        }
        Assert.Equal("?symbol=2330&mic_code=XTAI", handler.Query);
        Assert.Equal("apikey test-key", handler.Authorization);
    }

    private sealed class TestResponseHandler(string json) : HttpMessageHandler
    {
        public string? Query { get; private set; }
        public string? Authorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Query = request.RequestUri?.Query;
            Authorization = request.Headers.Authorization?.ToString();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
        }
    }
}
