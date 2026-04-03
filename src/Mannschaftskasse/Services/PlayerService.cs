using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Microsoft.EntityFrameworkCore;

namespace Mannschaftskasse.Services;

public sealed class PlayerService(AppDbContext db) : IPlayerService
{
    public async Task<IReadOnlyList<PlayerSummary>> GetAllSummariesAsync(string? season = null)
    {
        return await db.Players
            .AsNoTracking()
            .OrderBy(p => p.Name)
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
                    .Sum(pu => pu.AmountCent),
                IsActive = p.IsActive,
                LastReminderDate = p.LastReminderDate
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
                p.IsActive,
                p.Notes,
                p.LastReminderDate,
                p.LastReminderChannel,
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
            IsActive = player.IsActive,
            Notes = player.Notes,
            LastReminderDate = player.LastReminderDate,
            LastReminderChannel = player.LastReminderChannel,
            TotalOpenCent = openDues + openPunishments,
            TotalPaidCent = paidDues + paidPunishments,
            GuthabenCent = openCredit,
            Dues = player.Dues,
            Punishments = player.Punishments,
            Transactions = player.Transactions
        };
    }

    public async Task SetActiveAsync(int playerId, bool isActive)
    {
        var player = await db.Players.FindAsync(playerId).ConfigureAwait(false);
        if (player is null) return;
        player.IsActive = isActive;
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task MarkDueAsPaidAsync(int dueId, DateTime paymentDate)
    {
        var due = await db.Dues.FindAsync(dueId).ConfigureAwait(false);
        if (due is null || due.PaymentStatus == PaymentStatus.Paid) return;
        due.PaymentStatus = PaymentStatus.Paid;
        due.PaymentDate = paymentDate;
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task MarkPunishmentAsPaidAsync(int punishmentId, DateTime paidDate)
    {
        var punishment = await db.Punishments.FindAsync(punishmentId).ConfigureAwait(false);
        if (punishment is null || punishment.PaidDate.HasValue) return;
        punishment.PaidDate = paidDate;
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task MarkAllOpenAsPaidAsync(int playerId, DateTime paymentDate)
    {
        await db.Dues
            .Where(d => d.PlayerId == playerId && d.PaymentStatus == PaymentStatus.Unpaid)
            .ExecuteUpdateAsync(s => s
                .SetProperty(d => d.PaymentStatus, PaymentStatus.Paid)
                .SetProperty(d => d.PaymentDate, paymentDate))
            .ConfigureAwait(false);

        await db.Punishments
            .Where(p => p.PlayerId == playerId && p.PaidDate == null)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.PaidDate, paymentDate))
            .ConfigureAwait(false);
    }

    public async Task SaveNotesAsync(int playerId, string? notes)
    {
        var player = await db.Players.FindAsync(playerId).ConfigureAwait(false);
        if (player is null) return;
        player.Notes = notes;
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task AddPunishmentAsync(int playerId, string reason, int amountCent, DateTime date)
    {
        db.Punishments.Add(new Punishment
        {
            PlayerId = playerId,
            Reason = reason,
            AmountCent = amountCent,
            CreatedDate = date,
            PaidDate = null,
            IsArchived = false,
            Currency = "EUR"
        });
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task AddDirectPaymentAsync(int playerId, int amountCent, DateTime date, string subject)
    {
        db.Transactions.Add(new Transaction
        {
            PlayerId = playerId,
            AmountCent = amountCent,
            TransactionDate = date,
            Subject = subject,
            Type = TransactionType.DirectPayment,
            IsManual = true,
            Currency = "EUR",
            BalanceTotal = 0
        });
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task SaveReminderAsync(int playerId, DateTime date, string channel)
    {
        var player = await db.Players.FindAsync(playerId).ConfigureAwait(false);
        if (player is null) return;
        player.LastReminderDate = date;
        player.LastReminderChannel = channel;
        await db.SaveChangesAsync().ConfigureAwait(false);
    }

    public async Task<List<string>> GetDistinctReasonsAsync()
    {
        return await db.Punishments
            .AsNoTracking()
            .Where(p => !string.IsNullOrEmpty(p.Reason) && p.Reason != "Guthaben" && p.Reason != "Guthaben Rest")
            .Select(p => p.Reason)
            .Distinct()
            .OrderBy(r => r)
            .ToListAsync()
            .ConfigureAwait(false);
    }
}
