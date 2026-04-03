# Fahrplan - Mannschaftskasse POC

## Übersicht

Dieser Fahrplan beschreibt die schrittweise Implementierung des Mannschaftskasse-POC. Die Phasen bauen aufeinander auf - jede Phase muss abgeschlossen und getestet sein, bevor die nächste beginnt.

---

## Phase 1: Projektgrundgerüst

**Ziel**: Lauffähiges WPF-Projekt mit Datenbankanbindung.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 1.1 | Solution und WPF-Projekt erstellen | - | `Mannschaftskasse.sln`, `src/Mannschaftskasse/Mannschaftskasse.csproj` |
| 1.2 | NuGet-Packages installieren | 1.1 | Aktualisierte `.csproj` |
| 1.3 | Ordnerstruktur anlegen | 1.1 | Models/, Data/, Services/, ViewModels/, Views/, Converters/, Resources/ |
| 1.4 | Enums erstellen | 1.3 | `PaymentStatus.cs`, `TransactionType.cs`, `CsvFileType.cs` |
| 1.5 | Entity-Models erstellen | 1.4 | `Player.cs`, `Due.cs`, `Punishment.cs`, `Transaction.cs`, `ImportLog.cs` |
| 1.6 | AppDbContext implementieren | 1.5 | `AppDbContext.cs` |
| 1.7 | Initiale Migration erstellen | 1.6 | `Migrations/` |
| 1.8 | Datenbankverbindung testen | 1.7 | DB-Datei wird erstellt |

**Abnahmekriterium**: `dotnet build` erfolgreich, Datenbank wird beim Start angelegt.

---

## Phase 2: CSV-Import

**Ziel**: Alle drei CSV-Typen können importiert und korrekt in die Datenbank geschrieben werden.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 2.1 | CSV-Record-DTOs erstellen | Phase 1 | `DueCsvRecord.cs`, `PunishmentCsvRecord.cs`, `TransactionCsvRecord.cs` |
| 2.2 | CsvHelper ClassMaps erstellen | 2.1 | `DueCsvMap.cs`, `PunishmentCsvMap.cs`, `TransactionCsvMap.cs` |
| 2.3 | Dateityp-Erkennung implementieren | 2.2 | Methode in `CsvImportService.cs` |
| 2.4 | Dues-Import implementieren | 2.3 | Player-Upsert + Due-Upsert Logik |
| 2.5 | Punishments-Import implementieren | 2.3 | Player-Find/Create + Delete+Reinsert |
| 2.6 | Transactions-Import implementieren | 2.3 | Subject-Parsing + Player-Zuordnung + Delete+Reinsert |
| 2.7 | ImportLog-Logik implementieren | 2.4-2.6 | Logging nach jedem Import |
| 2.8 | Import mit echten CSV-Dateien testen | 2.7 | Verifizierte Datenbank-Inhalte |

**Abnahmekriterium**: Alle drei CSV-Dateien importiert, Datenbank enthält ~41 Spieler, 533 Dues, 2208 Punishments, 2735 Transactions. Re-Import erzeugt keine Duplikate.

---

## Phase 3: Services und ViewModels

**Ziel**: Vollständige Business-Logik und Datenaufbereitung für die UI.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 3.1 | DashboardService implementieren | Phase 2 | Aggregations-Queries (Offen/Bezahlt/Befreit, nach Typ) |
| 3.2 | PlayerService implementieren | Phase 2 | Spielerliste mit Zusammenfassung, Einzelspieler-Abfragen |
| 3.3 | PlayerSummary-DTO erstellen | 3.1-3.2 | `PlayerSummary.cs` (Name, Offene Beiträge, Offene Strafen, etc.) |
| 3.4 | DashboardViewModel implementieren | 3.1, 3.3 | Kennzahlen laden, Top-Schuldner-Liste |
| 3.5 | PlayerListViewModel implementieren | 3.2, 3.3 | Sortierbare/filterbare Spielerliste |
| 3.6 | PlayerDetailViewModel implementieren | 3.2 | Alle Daten eines Spielers laden |
| 3.7 | ImportViewModel implementieren | Phase 2 | OpenFileDialog, Import-Ausführung, Status-Anzeige |
| 3.8 | MainViewModel implementieren | 3.4-3.7 | Navigation zwischen Views |

**Abnahmekriterium**: Alle ViewModels laden korrekte Daten, Navigation funktioniert programmmatisch.

---

## Phase 4: UI-Views

**Ziel**: Funktionierende Benutzeroberfläche mit allen vier Ansichten.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 4.1 | CentToEuroConverter erstellen | - | `CentToEuroConverter.cs` |
| 4.2 | Basis-Styles definieren | - | `Resources/Styles.xaml` |
| 4.3 | MainWindow mit Navigation bauen | 3.8 | Sidebar + ContentControl + DataTemplates |
| 4.4 | DashboardView erstellen | 3.4, 4.1 | Kennzahl-Karten + Top-Schuldner-DataGrid |
| 4.5 | PlayerListView erstellen | 3.5, 4.1 | Suchfeld + sortierbare DataGrid |
| 4.6 | PlayerDetailView erstellen | 3.6, 4.1 | Zusammenfassung + 3 DataGrids |
| 4.7 | ImportView erstellen | 3.7 | Dateiauswahl + Fortschritt + Import-Historie |

**Abnahmekriterium**: Alle Views rendern korrekt, Daten werden angezeigt, Navigation funktioniert.

---

## Phase 5: Integration und Test

**Ziel**: Vollständig funktionierende Anwendung.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 5.1 | DI-Container in App.xaml.cs konfigurieren | Phase 3-4 | Service-Registrierung, DB-Migration beim Start |
| 5.2 | DataTemplates für ViewModel→View Mapping | 5.1 | In App.xaml definiert |
| 5.3 | End-to-End-Test: Import | 5.2 | Alle 3 CSVs über UI importieren |
| 5.4 | End-to-End-Test: Dashboard | 5.3 | Kennzahlen prüfen |
| 5.5 | End-to-End-Test: Spielerliste | 5.3 | Suche und Sortierung testen |
| 5.6 | End-to-End-Test: Spieler-Detail | 5.5 | Detail-Daten für mehrere Spieler prüfen |
| 5.7 | Re-Import-Test | 5.3 | Gleiche CSVs erneut importieren, keine Duplikate |
| 5.8 | Bugfixes und Feinschliff | 5.3-5.7 | Gefundene Probleme beheben |

**Abnahmekriterium**: Anwendung startet, Import funktioniert, Dashboard zeigt korrekte Werte, Spieler können durchsucht und im Detail angezeigt werden.

---

## Meilensteine

| Meilenstein | Phase | Beschreibung |
|-------------|-------|-------------|
| M1 | Phase 1 | Projekt baut, Datenbank wird erstellt |
| M2 | Phase 2 | CSV-Import funktioniert mit echten Daten |
| M3 | Phase 3 | Alle Berechnungen und Aggregationen korrekt |
| M4 | Phase 4 | UI vollständig, alle Views navigierbar |
| M5 | Phase 5 | POC ist einsatzbereit |
| M6 | Phase 6 (geplant) | Direkte Dateneingabe, Erinnerungen, UX-Komfort |

---

## Phase 6: Erweiterungen Phase 2

**Ziel**: Direkte Dateneingabe, Erinnerungsfunktionen, UX-Komfort.
Details in `docs/PRD_Erweiterungen.md`.

| Schritt | Beschreibung | Abhängigkeit | Artefakte |
|---------|-------------|--------------|-----------|
| 6.1 | D3: DatePickerDialog erstellen | - | `Views/DatePickerDialog.xaml(.cs)` |
| 6.2 | D3: MarkAsPaid-Commands auf Datepicker umstellen | 6.1 | `PlayerDetailViewModel.cs`, `PlayerService.cs` |
| 6.3 | A1: AddPunishmentDialog erstellen | 6.1 | `Views/AddPunishmentDialog.xaml(.cs)` |
| 6.4 | A1: AddPunishment-Command + Service-Methode | 6.3 | `IPlayerService.cs`, `PlayerService.cs`, `PlayerDetailViewModel.cs` |
| 6.5 | B1: Migration AddPlayerReminder | - | `Migrations/` |
| 6.6 | B1: Erinnerungs-Panel + SaveReminder-Command | 6.5 | `PlayerDetailView.xaml`, `PlayerDetailViewModel.cs` |
| 6.7 | E3: Statusbar in MainWindow | - | `MainWindow.xaml`, `MainViewModel.cs` |
| 6.8 | D2: ImportError-DTO + Fehlerprotokoll in ImportView | - | `Services/ImportResult.cs`, `CsvImportService.cs`, `ImportView.xaml` |
| 6.9 | B2: Einzelrechnung in Zwischenablage | - | `PlayerDetailViewModel.cs` |
| 6.10 | A2: Migration AddDirectPayment + TransactionType-Enum | - | `Models/TransactionType.cs`, `Migrations/` |
| 6.11 | A2: AddDirectPaymentDialog + Command + Re-Import-Schutz | 6.1, 6.10 | `Views/AddDirectPaymentDialog.xaml(.cs)`, `CsvImportService.cs` |
| 6.12 | E1: Schnellsuche in Sidebar | - | `MainWindow.xaml`, `MainViewModel.cs` |
| 6.13 | C1: Saisonfilter + Service-Parameter | - | `MainViewModel.cs`, `DashboardService.cs`, `PlayerService.cs` |

**Abnahmekriterium**: Alle 9 Features aus `PRD_Erweiterungen.md` funktionieren laut Akzeptanzkriterien.
