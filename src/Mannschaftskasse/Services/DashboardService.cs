using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Microsoft.EntityFrameworkCore;

namespace Mannschaftskasse.Services;

public sealed class DashboardService(AppDbContext db) : IDashboardService
{
    public async Task<DashboardStats> GetStatsAsync(string? season = null)
    {
        var dueStats = await db.Dues
            .Where(d => !d.IsArchived && d.Player.IsActive
                        && (season == null || d.DueName == season))
            .GroupBy(d => d.PaymentStatus)
            .Select(g => new { Status = g.Key, Total = g.Sum(d => d.AmountCent) })
            .ToListAsync()
            .ConfigureAwait(false);

        var openDues = dueStats.FirstOrDefault(x => x.Status == PaymentStatus.Unpaid)?.Total ?? 0;
        var paidDues = dueStats.FirstOrDefault(x => x.Status == PaymentStatus.Paid)?.Total ?? 0;
        var exemptDues = dueStats.FirstOrDefault(x => x.Status == PaymentStatus.Exempt)?.Total ?? 0;

        var punishmentStats = await db.Punishments
            .Where(p => p.Reason != "Guthaben" && p.Reason != "Guthaben Rest" && p.Player.IsActive)
            .GroupBy(p => p.PaidDate == null ? 0 : 1)
            .Select(g => new { Paid = g.Key, Total = g.Sum(p => p.AmountCent) })
            .ToListAsync()
            .ConfigureAwait(false);

        var openPunishments = punishmentStats.FirstOrDefault(x => x.Paid == 0)?.Total ?? 0;
        var paidPunishments = punishmentStats.FirstOrDefault(x => x.Paid == 1)?.Total ?? 0;

        var openCredit = await db.Punishments
            .Where(p => p.PaidDate == null && (p.Reason == "Guthaben" || p.Reason == "Guthaben Rest") && p.Player.IsActive)
            .SumAsync(p => p.AmountCent)
            .ConfigureAwait(false);

        var playerCount = await db.Players.Where(p => p.IsActive).CountAsync().ConfigureAwait(false);

        var topDebtors = await db.Players
            .Where(p => p.IsActive)
            .Select(p => new PlayerSummary
            {
                PlayerId = p.Id,
                Name = p.Name,
                OpenDuesCent = p.Dues
                    .Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Unpaid
                                && (season == null || d.DueName == season))
                    .Sum(d => d.AmountCent),
                PaidDuesCent = p.Dues
                    .Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Paid
                                && (season == null || d.DueName == season))
                    .Sum(d => d.AmountCent),
                ExemptDuesCent = p.Dues
                    .Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Exempt
                                && (season == null || d.DueName == season))
                    .Sum(d => d.AmountCent),
                OpenPunishmentsCent = p.Punishments
                    .Where(pu => pu.PaidDate == null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest")
                    .Sum(pu => pu.AmountCent),
                PaidPunishmentsCent = p.Punishments
                    .Where(pu => pu.PaidDate != null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest")
                    .Sum(pu => pu.AmountCent),
                OpenCreditCent = p.Punishments
                    .Where(pu => pu.PaidDate == null && (pu.Reason == "Guthaben" || pu.Reason == "Guthaben Rest"))
                    .Sum(pu => pu.AmountCent)
            })
            .OrderByDescending(p => p.OpenDuesCent + p.OpenPunishmentsCent)
            .Take(10)
            .ToListAsync()
            .ConfigureAwait(false);

        return new DashboardStats
        {
            OpenDuesCent = openDues,
            PaidDuesCent = paidDues,
            ExemptDuesCent = exemptDues,
            OpenPunishmentsCent = openPunishments,
            PaidPunishmentsCent = paidPunishments,
            OpenCreditCent = openCredit,
            TotalOpenCent = openDues + openPunishments,
            TotalPaidCent = paidDues + paidPunishments,
            TotalExemptCent = exemptDues,
            PlayerCount = playerCount,
            TopDebtors = topDebtors
        };
    }
}
