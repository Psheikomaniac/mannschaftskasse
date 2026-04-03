using Mannschaftskasse.Data;
using Microsoft.EntityFrameworkCore;

namespace Mannschaftskasse.Services;

public sealed class PunishmentStatsService(AppDbContext db) : IPunishmentStatsService
{
    public async Task<List<PunishmentStat>> GetStatsAsync() =>
        await db.Punishments
            .AsNoTracking()
            .GroupBy(p => p.Reason)
            .Select(g => new PunishmentStat
            {
                Reason = g.Key,
                Count = g.Count(),
                TotalCent = g.Sum(p => p.AmountCent),
                OpenCent = g.Where(p => p.PaidDate == null).Sum(p => p.AmountCent)
            })
            .OrderByDescending(s => s.TotalCent)
            .ToListAsync()
            .ConfigureAwait(false);
}
