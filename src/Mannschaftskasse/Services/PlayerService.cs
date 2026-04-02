using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Microsoft.EntityFrameworkCore;

namespace Mannschaftskasse.Services;

public sealed class PlayerService(AppDbContext db) : IPlayerService
{
    public async Task<IReadOnlyList<PlayerSummary>> GetAllSummariesAsync()
    {
        return await db.Players
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new PlayerSummary
            {
                PlayerId = p.Id,
                Name = p.Name,
                OpenDuesCent = p.Dues.Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Unpaid).Sum(d => d.AmountCent),
                PaidDuesCent = p.Dues.Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Paid).Sum(d => d.AmountCent),
                ExemptDuesCent = p.Dues.Where(d => !d.IsArchived && d.PaymentStatus == PaymentStatus.Exempt).Sum(d => d.AmountCent),
                OpenPunishmentsCent = p.Punishments.Where(pu => pu.PaidDate == null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest").Sum(pu => pu.AmountCent),
                PaidPunishmentsCent = p.Punishments.Where(pu => pu.PaidDate != null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest").Sum(pu => pu.AmountCent),
                OpenCreditCent = p.Punishments.Where(pu => pu.PaidDate == null && (pu.Reason == "Guthaben" || pu.Reason == "Guthaben Rest")).Sum(pu => pu.AmountCent)
            })
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task<PlayerDetail> GetDetailAsync(int playerId)
    {
        var player = await db.Players
            .AsNoTracking()
            .Where(p => p.Id == playerId)
            .Select(p => new
            {
                p.Id,
                p.Name,
                Dues = p.Dues.Where(d => !d.IsArchived).OrderByDescending(d => d.CreatedDate).ToList(),
                Punishments = p.Punishments.OrderByDescending(pu => pu.CreatedDate).ToList(),
                Transactions = p.Transactions.OrderByDescending(t => t.TransactionDate).ToList()
            })
            .FirstOrDefaultAsync()
            .ConfigureAwait(false);

        if (player is null)
            throw new KeyNotFoundException($"Spieler mit ID {playerId} nicht gefunden.");

        var openDues = player.Dues.Where(d => d.PaymentStatus == PaymentStatus.Unpaid).Sum(d => d.AmountCent);
        var openPunishments = player.Punishments.Where(pu => pu.PaidDate == null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest").Sum(pu => pu.AmountCent);
        var paidDues = player.Dues.Where(d => d.PaymentStatus == PaymentStatus.Paid).Sum(d => d.AmountCent);
        var paidPunishments = player.Punishments.Where(pu => pu.PaidDate != null && pu.Reason != "Guthaben" && pu.Reason != "Guthaben Rest").Sum(pu => pu.AmountCent);
        var openCredit = player.Punishments.Where(pu => pu.PaidDate == null && (pu.Reason == "Guthaben" || pu.Reason == "Guthaben Rest")).Sum(pu => pu.AmountCent);

        return new PlayerDetail
        {
            PlayerId = player.Id,
            Name = player.Name,
            TotalOpenCent = openDues + openPunishments,
            TotalPaidCent = paidDues + paidPunishments,
            GuthabenCent = openCredit,
            Dues = player.Dues,
            Punishments = player.Punishments,
            Transactions = player.Transactions
        };
    }
}
