using Mannschaftskasse.Data;
using Mannschaftskasse.Models;
using Mannschaftskasse.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var dbPath = Path.Combine(Path.GetTempPath(), "mka_import_test.db");
File.Delete(dbPath);
Console.WriteLine($"Test-DB: {dbPath}");

var services = new ServiceCollection();
services.AddDbContext<AppDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));
services.AddTransient<ICsvImportService, CsvImportService>();
var sp = services.BuildServiceProvider();

using var scope = sp.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
db.Database.Migrate();
Console.WriteLine("Datenbank migriert.");

var importer = scope.ServiceProvider.GetRequiredService<ICsvImportService>();

// Finde data/-Ordner relativ zum Assembly-Verzeichnis aufwärts
var searchDir = new DirectoryInfo(AppContext.BaseDirectory);
string? dataDir = null;
while (searchDir is not null)
{
    var candidate = Path.Combine(searchDir.FullName, "data");
    if (Directory.Exists(candidate)) { dataDir = candidate; break; }
    searchDir = searchDir.Parent;
}

Console.WriteLine($"Data-Ordner: {dataDir}");
if (dataDir is null) { Console.WriteLine("FEHLER: data/-Ordner nicht gefunden!"); return; }

var progress = new Progress<string>(Console.WriteLine);

foreach (var file in Directory.GetFiles(dataDir, "cashbox-*.csv").Order())
{
    Console.Write($"\nImportiere {Path.GetFileName(file)}... ");
    try
    {
        var result = await importer.ImportAsync(file, progress);
        Console.WriteLine($"\n  -> {result.RecordsImported} importiert, {result.RecordsSkipped} übersprungen, {result.PlayersCreated} neue Spieler");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n  FEHLER: {ex.Message}");
        if (ex.InnerException is not null) Console.WriteLine($"  Inner: {ex.InnerException.Message}");
    }
}

Console.WriteLine("\n=== Ergebnis ===");
Console.WriteLine($"Spieler:       {await db.Players.CountAsync()}");
Console.WriteLine($"Beiträge:      {await db.Dues.CountAsync()}");
Console.WriteLine($"Strafen:       {await db.Punishments.CountAsync()}");
Console.WriteLine($"Transaktionen: {await db.Transactions.CountAsync()}");
Console.WriteLine($"Import-Logs:   {await db.ImportLogs.CountAsync()}");

var topDebtors = await db.Players
    .Select(p => new
    {
        p.Name,
        OpenDues = p.Dues.Where(d => d.PaymentStatus == PaymentStatus.Unpaid).Sum(d => d.AmountCent),
        OpenPunishments = p.Punishments.Where(pu => pu.PaidDate == null).Sum(pu => pu.AmountCent)
    })
    .OrderByDescending(p => p.OpenDues + p.OpenPunishments)
    .Take(5)
    .ToListAsync();

Console.WriteLine("\nTop 5 offene Beträge:");
foreach (var p in topDebtors)
    Console.WriteLine($"  {p.Name,-25} Beiträge: {p.OpenDues / 100m,8:N2} €  Strafen: {p.OpenPunishments / 100m,8:N2} €");
