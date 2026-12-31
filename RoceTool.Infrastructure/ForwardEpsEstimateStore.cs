using Microsoft.EntityFrameworkCore;
using RoceTool.Core;

namespace RoceTool.Infrastructure;

public sealed class ForwardEpsEstimateStore(RoceDbContext db)
{
    public Task<List<ForwardEpsEstimate>> GetAsync(string stockNo, int fiscalYear, CancellationToken cancellationToken) =>
        db.ForwardEpsEstimates.AsNoTracking()
            .Where(x => x.StockNo == stockNo && x.FiscalYear == fiscalYear)
            .ToListAsync(cancellationToken);

    public Task SaveAsync(ForwardEpsEstimate estimate, CancellationToken cancellationToken) =>
        db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "ForwardEpsEstimates"
                ("StockNo", "FiscalYear", "IsManual", "LowEps", "AverageEps", "HighEps", "AnalystCount", "PeLimit", "Reference", "CapturedAt")
            VALUES ({estimate.StockNo}, {estimate.FiscalYear}, {estimate.IsManual}, {estimate.LowEps}, {estimate.AverageEps},
                {estimate.HighEps}, {estimate.AnalystCount}, {estimate.PeLimit}, {estimate.Reference}, {estimate.CapturedAt})
            ON CONFLICT ("StockNo", "FiscalYear", "IsManual") DO UPDATE SET
                "LowEps" = excluded."LowEps", "AverageEps" = excluded."AverageEps", "HighEps" = excluded."HighEps",
                "AnalystCount" = excluded."AnalystCount", "PeLimit" = excluded."PeLimit",
                "Reference" = excluded."Reference", "CapturedAt" = excluded."CapturedAt";
            """, cancellationToken);
}
