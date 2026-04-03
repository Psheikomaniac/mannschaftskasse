using CsvHelper;
using CsvHelper.Configuration;
using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services.CsvMaps;
using Mannschaftskasse.Services.CsvRecords;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Mannschaftskasse.Services;

public sealed partial class CsvImportService(AppDbContext db) : ICsvImportService
{
    private static readonly CsvConfiguration CsvConfig = new(CultureInfo.InvariantCulture)
    {
        Delimiter = ";",
        HasHeaderRecord = true,
        Encoding = new UTF8Encoding(true),
        Mode = CsvMode.RFC4180,
        MissingFieldFound = null,   // unbekannte Spalten ignorieren
        BadDataFound = null
    };

    [GeneratedRegex(@"^(Beitr[äa]ge|Strafen|Storno Strafe):\s+(.+?)\s+\((.+)\)$")]
    private static partial Regex SubjectRegex();

    public CsvFileType DetectFileType(string filePath)
    {
        using var reader = new StreamReader(filePath, new UTF8Encoding(true));
        var header = reader.ReadLine() ?? string.Empty;

        if (header.Contains("due_name")) return CsvFileType.Dues;
        if (header.Contains("penatly_created")) return CsvFileType.Punishments;
        if (header.Contains("transaction_date")) return CsvFileType.Transactions;

        throw new InvalidDataException($"Unbekannter CSV-Typ. Header: {header[..Math.Min(100, header.Length)]}");
    }

    public async Task<ImportResult> ImportAsync(string filePath, IProgress<string>? progress = null)
    {
        var fileType = DetectFileType(filePath);
        var fileName = Path.GetFileName(filePath);

        var result = fileType switch
        {
            CsvFileType.Dues => await ImportDuesAsync(filePath, progress).ConfigureAwait(false),
            CsvFileType.Punishments => await ImportPunishmentsAsync(filePath, progress).ConfigureAwait(false),
            CsvFileType.Transactions => await ImportTransactionsAsync(filePath, progress).ConfigureAwait(false),
            _ => throw new ArgumentOutOfRangeException(nameof(fileType))
        };

        db.ImportLogs.Add(new ImportLog
        {
            ImportedAt = DateTime.Now,
            FileName = fileName,
            FileType = fileType.ToString(),
            RecordsImported = result.RecordsImported,
            RecordsSkipped = result.RecordsSkipped
        });
        await db.SaveChangesAsync().ConfigureAwait(false);

        return result;
    }

    private async Task<ImportResult> ImportDuesAsync(string filePath, IProgress<string>? progress)
    {
        var records = ReadCsv<DueCsvRecord, DueCsvMap>(filePath);
        int imported = 0, skipped = 0, playersCreated = 0;
        var errors = new List<ImportError>();
        int lineNumber = 2; // 1-based, first data row is line 2

        var playersByName = await db.Players
            .ToDictionaryAsync(p => p.Name, StringComparer.Ordinal)
            .ConfigureAwait(false);
        var existingDues = await db.Dues
            .ToDictionaryAsync(d => (d.PlayerId, d.DueName))
            .ConfigureAwait(false);

        foreach (var record in records)
        {
            if (string.IsNullOrWhiteSpace(record.Username) || string.IsNullOrWhiteSpace(record.DueName))
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = record.Username ?? string.Empty, Reason = "Spielername oder Beitragsname leer" });
                skipped++;
                lineNumber++;
                continue;
            }

            try
            {
                if (!playersByName.TryGetValue(record.Username, out var player))
                {
                    player = new Player { Name = record.Username, ExternalUserId = record.UserId };
                    db.Players.Add(player);
                    await db.SaveChangesAsync().ConfigureAwait(false);
                    playersByName[player.Name] = player;
                    playersCreated++;
                }
                else if (player.ExternalUserId is null && !string.IsNullOrWhiteSpace(record.UserId))
                {
                    player.ExternalUserId = record.UserId;
                }

                var createdDate = ParseDate(record.DueCreated, "dd-MM-yyyy");
                var paymentDate = ParseDateNullable(record.UserPaymentDate, "yyyy-MM-dd");
                var paymentStatus = record.UserPaid switch
                {
                    "STATUS_PAID" => PaymentStatus.Paid,
                    "STATUS_EXEMPT" => PaymentStatus.Exempt,
                    _ => PaymentStatus.Unpaid
                };

                if (existingDues.TryGetValue((player.Id, record.DueName), out var due))
                {
                    due.AmountCent = ParseCent(record.DueAmount);
                    due.PaymentStatus = paymentStatus;
                    due.PaymentDate = paymentDate;
                    due.IsArchived = record.DueArchived.Equals("YES", StringComparison.OrdinalIgnoreCase);
                    due.CreatedDate = createdDate;
                }
                else
                {
                    var newDue = new Due
                    {
                        PlayerId = player.Id,
                        DueName = record.DueName,
                        CreatedDate = createdDate,
                        AmountCent = ParseCent(record.DueAmount),
                        Currency = record.DueCurrency.Length > 0 ? record.DueCurrency : "EUR",
                        IsArchived = record.DueArchived.Equals("YES", StringComparison.OrdinalIgnoreCase),
                        PaymentStatus = paymentStatus,
                        PaymentDate = paymentDate
                    };
                    db.Dues.Add(newDue);
                    existingDues[(player.Id, record.DueName)] = newDue;
                }

                imported++;
            }
            catch (Exception ex)
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = record.Username, Reason = ex.Message });
                skipped++;
            }

            if (imported % 50 == 0)
                progress?.Report($"Beiträge: {imported} verarbeitet...");

            lineNumber++;
        }

        await db.SaveChangesAsync().ConfigureAwait(false);
        return new ImportResult
        {
            RecordsImported = imported,
            RecordsSkipped = skipped,
            PlayersCreated = playersCreated,
            FileType = "Dues",
            Errors = errors
        };
    }

    private async Task<ImportResult> ImportPunishmentsAsync(string filePath, IProgress<string>? progress)
    {
        var records = ReadCsv<PunishmentCsvRecord, PunishmentCsvMap>(filePath);
        int imported = 0, skipped = 0, playersCreated = 0;
        var errors = new List<ImportError>();
        int lineNumber = 2;

        progress?.Report("Alte Strafen werden gelöscht...");
        await db.Punishments.ExecuteDeleteAsync().ConfigureAwait(false);

        var playersByName = await db.Players
            .ToDictionaryAsync(p => p.Name, StringComparer.Ordinal)
            .ConfigureAwait(false);

        var batch = new List<Punishment>(200);

        foreach (var record in records)
        {
            if (string.IsNullOrWhiteSpace(record.PenatlyUser))
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = string.Empty, Reason = "Spielername leer" });
                skipped++;
                lineNumber++;
                continue;
            }

            try
            {
                if (!playersByName.TryGetValue(record.PenatlyUser, out var player))
                {
                    player = new Player { Name = record.PenatlyUser };
                    db.Players.Add(player);
                    await db.SaveChangesAsync().ConfigureAwait(false);
                    playersByName[player.Name] = player;
                    playersCreated++;
                }

                batch.Add(new Punishment
                {
                    PlayerId = player.Id,
                    CreatedDate = ParseDate(record.PenatlyCreated, "dd-MM-yyyy"),
                    Reason = record.PenatlyReason,
                    IsArchived = record.PenatlyArchived.Equals("YES", StringComparison.OrdinalIgnoreCase),
                    PaidDate = ParseDateNullable(record.PenatlyPaid, "dd-MM-yyyy"),
                    AmountCent = ParseCent(record.PenatlyAmount),
                    Currency = "EUR"
                });

                imported++;
            }
            catch (Exception ex)
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = record.PenatlyUser, Reason = ex.Message });
                skipped++;
            }

            if (batch.Count >= 200)
            {
                db.Punishments.AddRange(batch);
                await db.SaveChangesAsync().ConfigureAwait(false);
                batch.Clear();
                progress?.Report($"Strafen: {imported} verarbeitet...");
            }

            lineNumber++;
        }

        if (batch.Count > 0)
        {
            db.Punishments.AddRange(batch);
            await db.SaveChangesAsync().ConfigureAwait(false);
        }

        return new ImportResult
        {
            RecordsImported = imported,
            RecordsSkipped = skipped,
            PlayersCreated = playersCreated,
            FileType = "Punishments",
            Errors = errors
        };
    }

    private async Task<ImportResult> ImportTransactionsAsync(string filePath, IProgress<string>? progress)
    {
        var records = ReadCsv<TransactionCsvRecord, TransactionCsvMap>(filePath);
        int imported = 0, skipped = 0;
        var errors = new List<ImportError>();
        int lineNumber = 2;

        // Nur CSV-importierte Transaktionen löschen — manuell erfasste bleiben erhalten
        progress?.Report("Alte CSV-Transaktionen werden gelöscht...");
        await db.Transactions.Where(t => !t.IsManual).ExecuteDeleteAsync().ConfigureAwait(false);

        var playersByName = await db.Players
            .ToDictionaryAsync(p => p.Name, StringComparer.Ordinal)
            .ConfigureAwait(false);

        var batch = new List<Transaction>(200);

        foreach (var record in records)
        {
            if (string.IsNullOrWhiteSpace(record.TransactionDate))
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = string.Empty, Reason = "Transaktionsdatum leer" });
                skipped++;
                lineNumber++;
                continue;
            }

            try
            {
                var (type, refName, refReason) = ParseSubject(record.TransactionSubject);

                int? playerId = null;
                if (refName is not null && playersByName.TryGetValue(refName, out var player))
                    playerId = player.Id;

                batch.Add(new Transaction
                {
                    PlayerId = playerId,
                    TransactionDate = ParseDate(record.TransactionDate, "dd-MM-yyyy"),
                    AmountCent = ParseCent(record.TransactionAmount),
                    Currency = "EUR",
                    Subject = record.TransactionSubject,
                    Type = type,
                    IsManual = false,
                    ReferenceName = refName,
                    ReferenceReason = refReason,
                    BalanceTotal = ParseCent(record.BalanceTotal)
                });

                imported++;
            }
            catch (Exception ex)
            {
                errors.Add(new ImportError { LineNumber = lineNumber, RawValue = record.TransactionDate, Reason = ex.Message });
                skipped++;
            }

            if (batch.Count >= 200)
            {
                db.Transactions.AddRange(batch);
                await db.SaveChangesAsync().ConfigureAwait(false);
                batch.Clear();
                progress?.Report($"Transaktionen: {imported} verarbeitet...");
            }

            lineNumber++;
        }

        if (batch.Count > 0)
        {
            db.Transactions.AddRange(batch);
            await db.SaveChangesAsync().ConfigureAwait(false);
        }

        return new ImportResult
        {
            RecordsImported = imported,
            RecordsSkipped = skipped,
            PlayersCreated = 0,
            FileType = "Transactions",
            Errors = errors
        };
    }

    private static IEnumerable<TRecord> ReadCsv<TRecord, TMap>(string filePath)
        where TMap : ClassMap<TRecord>
    {
        using var reader = new StreamReader(filePath, new UTF8Encoding(true));
        using var csv = new CsvReader(reader, CsvConfig);
        csv.Context.RegisterClassMap<TMap>();
        return csv.GetRecords<TRecord>().ToList(); // ToList() materialisiert bevor reader geschlossen wird
    }

    private static (TransactionType Type, string? RefName, string? RefReason) ParseSubject(string subject)
    {
        var match = SubjectRegex().Match(subject);
        if (!match.Success)
            return (TransactionType.Other, null, null);

        var type = match.Groups[1].Value switch
        {
            "Beiträge" or "Beitraege" => TransactionType.Due,
            "Strafen" => TransactionType.Punishment,
            "Storno Strafe" => TransactionType.Reversal,
            _ => TransactionType.Other
        };

        return (type, match.Groups[2].Value, match.Groups[3].Value);
    }

    private static DateTime ParseDate(string value, string format)
    {
        if (DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            return date;
        return DateTime.MinValue;
    }

    private static DateTime? ParseDateNullable(string value, string format)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (DateTime.TryParseExact(value, format, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date))
            return date;
        return null;
    }

    private static int ParseCent(string value)
    {
        if (int.TryParse(value, out var cent)) return cent;
        return 0;
    }
}
