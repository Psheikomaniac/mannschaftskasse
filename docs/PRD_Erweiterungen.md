# PRD Erweiterungen – Mannschaftskasse Phase 2

## 1. Übersicht

Dieses Dokument beschreibt die zweite Ausbaustufe der Mannschaftskasse-App nach Abschluss
der initialen vier Erweiterungsfeatures (Backup/Restore, CSV-Export, Strafenstatistik, Notizen).
Die hier definierten Features ergänzen die Anwendung um direkte Dateneingabe,
Erinnerungsfunktionen und UX-Verbesserungen.

### 1.1 Aktueller Funktionsstand (Stand April 2026)

| Feature | Status |
|---------|--------|
| Dashboard mit Kennzahlen + Top-Schuldner | ✅ |
| Spielerliste (aktiv/inaktiv, Suche) | ✅ |
| Spieler-Detail (Beiträge, Strafen, Transaktionen) | ✅ |
| CSV-Import (Dues, Punishments, Transactions) | ✅ |
| Als bezahlt markieren (Einzel + Alle) | ✅ |
| Inaktive Spieler | ✅ |
| CSV-Export offene Posten | ✅ |
| Backup / Restore | ✅ |
| Strafenstatistik-Seite | ✅ |
| Notizen pro Spieler | ✅ |

### 1.2 Priorisierung Phase 2

| Prio | ID | Feature | Aufwand | Nutzen |
|------|----|---------|---------|--------|
| 1 | A1 | Strafe manuell erfassen | Gering | ⭐⭐⭐ |
| 2 | B1 | Zahlungserinnerung protokollieren | Gering | ⭐⭐⭐ |
| 3 | D3 | Zahlungsdatum manuell wählen | Gering | ⭐⭐ |
| 4 | E3 | Statusbar | Gering | ⭐⭐ |
| 5 | D2 | Import-Fehlerprotokoll | Gering | ⭐⭐ |
| 6 | A2 | Direktzahlung erfassen | Mittel | ⭐⭐⭐ |
| 7 | C1 | Saisonfilter | Mittel | ⭐⭐ |
| 8 | B2 | Spieler-Einzelrechnung exportieren | Mittel | ⭐⭐⭐ |
| 9 | E1 | Globale Schnellsuche | Mittel | ⭐⭐ |

---

## 2. Feature-Spezifikationen

### A1 — Strafe manuell erfassen

**Ziel**: Kassenwart kann eine Strafe direkt in der App anlegen, ohne SpielerPlus-Import.

**Auslöser**: Button "＋ Strafe" auf der Spieler-Detailseite (im Header neben "← Zurück").

**Dialog-Felder**:

| Feld | Typ | Pflicht | Standardwert |
|------|-----|---------|--------------|
| Grund | ComboBox (editierbar) mit bekannten Gründen als Vorschläge | Ja | leer |
| Betrag | NumericTextBox (Eingabe in Euro, Speicherung in Cent) | Ja | 0 |
| Datum | DatePicker | Ja | heute |

**Bekannte Gründe**: Werden live aus der DB geladen via `SELECT DISTINCT Reason FROM Punishments ORDER BY Reason`.

**Speichern**: Erzeugt einen neuen `Punishment`-Datensatz:
- `PlayerId` = aktueller Spieler
- `Reason` = eingegebener Grund
- `AmountCent` = Betrag × 100
- `CreatedDate` = gewähltes Datum
- `PaidDate` = null (offen)
- `IsArchived` = false

**Datenmodell**: Keine Änderung nötig. `Punishment` hat alle benötigten Felder.

**Abnahmekriterium**: Neue Strafe erscheint sofort im Strafen-Tab des Spielers und
in der Strafenstatistik-Übersicht.

---

### A2 — Direktzahlung erfassen

**Ziel**: Kassenwart erhält Bargeld oder Banküberweisung → direkt als Zahlung erfassen,
ohne dass ein konkreter Beitrag/Strafe markiert werden muss.

**Auslöser**: Button "＋ Zahlung" auf der Spieler-Detailseite.

**Dialog-Felder**:

| Feld | Typ | Pflicht | Standardwert |
|------|-----|---------|--------------|
| Betrag | NumericTextBox (in Euro) | Ja | 0 |
| Datum | DatePicker | Ja | heute |
| Betreff | TextBox | Nein | "Direktzahlung" |

**Datenmodell — neues Feld `Transaction.IsManual` (bool, default false)**:
Markiert manuell erfasste Transaktionen vs. CSV-importierte.

**Neuer `TransactionType`-Enum-Wert**: `DirectPayment`

**Wichtig**: Manuell erfasste Transaktionen dürfen beim Re-Import NICHT überschrieben werden.
Die bestehende Delete+Reinsert-Strategie für Transactions muss auf `WHERE IsManual = 0` eingeschränkt werden.

**DB-Migration**: `AddDirectPayment`

**Abnahmekriterium**: Transaktion erscheint im Transaktionen-Tab des Spielers und bleibt
nach einem Re-Import der Transactions-CSV erhalten.

---

### B1 — Zahlungserinnerung protokollieren

**Ziel**: Kassenwart kann festhalten, wann und wie er einen Spieler zuletzt erinnert hat.

**UI** (Spieler-Detail, unterhalb der Notizen):

```
LETZTE ERINNERUNG
[Noch nie erinnert]  oder  [WhatsApp am 01.04.2026]

[Erinnerung vermerken ▼]  →  WhatsApp | E-Mail | Telefon | Persönlich
```

**Datenmodell — 2 neue Felder in `Player`**:

| Feld | Typ | Beschreibung |
|------|-----|-------------|
| `LastReminderDate` | `DateTime?` | Datum der letzten Erinnerung (null = noch nie) |
| `LastReminderChannel` | `string?` | Kanal: "WhatsApp", "E-Mail", "Telefon", "Persönlich" |

**DB-Migration**: `AddPlayerReminder`

**Spielerliste**: Spieler, die seit mehr als 14 Tagen nicht erinnert wurden und noch offene Posten
haben, werden durch ein kleines ⚠-Icon in der Namensspalte hervorgehoben (optional).

**Abnahmekriterium**: Kanal wählen → Datum und Kanal werden gespeichert und sofort angezeigt.

---

### B2 — Spieler-Einzelrechnung exportieren

**Ziel**: Formatierte Aufstellung offener Posten für einen Spieler — zum Kopieren in WhatsApp/E-Mail.

**Auslöser**: Button "Rechnung kopieren" auf Spieler-Detail (nur sichtbar wenn `TotalOpenCent > 0`).

**Text-Template**:

```
Hallo [Name],

dein aktueller Schuldenstand in der Mannschaftskasse:

Offene Beiträge:
  [DueName]: [Betrag €]
  ...

Offene Strafen:
  [Datum] – [Grund]: [Betrag €]
  ...

Gesamt offen: [TotalOpen €]

Bitte überweise den Betrag oder gib ihn beim nächsten Training ab.

Viele Grüße
[KassenwartName]
```

**Implementierung**: Text in `System.Windows.Clipboard.SetText(...)` schreiben.
Kein PDF-NuGet benötigt. Optional: zusätzlicher SaveFileDialog für .txt-Export.

**Kassenwart-Name**: Konstante im Code (initial "Kassenwart"), später konfigurierbar.

**Abnahmekriterium**: Text wird in Zwischenablage kopiert, Bestätigungs-MessageBox erscheint.

---

### C1 — Saisonfilter

**Ziel**: Nur Beiträge einer bestimmten Saison in Dashboard und Spielerliste anzeigen.

**Saison-Erkennung** (aus bestehendem `DueName`-Feld):
- `"Saison2425"` → "2024/25"
- `"Saison2526"` → "2025/26"
- Alle anderen Namen → erscheinen unter "Alle"

**Verfügbare Saisons**: Werden dynamisch aus der DB ermittelt:
`SELECT DISTINCT DueName FROM Dues WHERE DueName LIKE 'Saison%'`

**UI**: DropDown-ComboBox in der Sidebar unterhalb der Nav-Buttons:

```
Saison: [Alle ▼]  →  Alle | 2024/25 | 2025/26
```

**Auswirkung auf Dashboard**:
- Kennzahlen-Karten: nur Dues der gewählten Saison (oder alle wenn "Alle")
- Strafen: immer ungefiltert (saisonübergreifend)

**Auswirkung auf Spielerliste**:
- `OpenDuesCent` / `PaidDuesCent`: nur aus gewählter Saison

**Implementierung**:
- Globales `[ObservableProperty] string? _selectedSeason` im `MainViewModel`
- `DashboardService.GetStatsAsync(string? season)` — optionaler Filter-Parameter
- `PlayerService.GetAllSummariesAsync(string? season)` — desgleichen

**Abnahmekriterium**: Saison wählen → Dashboard und Spielerliste aktualisieren sich sofort.

---

### D2 — Import-Fehlerprotokoll

**Ziel**: Nach einem Import anzeigen, welche Zeilen übersprungen wurden und warum.

**Aktueller Zustand**: `ImportResult.RecordsSkipped` enthält nur eine Zahl, keine Details.

**Erweiterung `ImportResult.cs`**:

```csharp
public sealed class ImportError
{
    public int LineNumber { get; init; }
    public string RawValue { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}

// In ImportResult:
public List<ImportError> Errors { get; init; } = [];
```

**UI in `ImportView.xaml`**: Unterhalb der Statusmeldung ein aufklappbarer Bereich:

```
▶ 3 Zeilen übersprungen (aufklappen)
  Zeile 14: "..." → Spieler nicht gefunden
  Zeile 27: "..." → Ungültiges Datumsformat
```

Implementiert via `Expander`-Control und DataGrid.

**Abnahmekriterium**: Import mit einer CSV die fehlerhafte Zeilen enthält → Fehlerliste erscheint.

---

### D3 — Zahlungsdatum manuell wählen

**Ziel**: Beim "Als bezahlt markieren" ein beliebiges Datum wählen statt immer `DateTime.Today`.

**UI**: Kleiner Dialog vor dem Speichern:

```
┌─ Zahlungsdatum ──────────────┐
│  [03.04.2026  ▼]             │
│  [Speichern]   [Abbrechen]   │
└──────────────────────────────┘
```

**Implementierung**: Eigenes `DatePickerDialog`-Window (XAML) mit `DatePicker`-Control.
Gibt `DateTime?` zurück — `null` bedeutet Abgebrochen.

**Betrifft alle drei "Bezahlt"-Aktionen**:
- Einzelne Due
- Einzelne Strafe
- "Alle offenen als bezahlt markieren"

**Datenmodell**: Keine Änderung. `Due.PaymentDate` und `Punishment.PaidDate` bereits vorhanden.

**Abnahmekriterium**: Datum im Dialog wählen → korrekt in DB gespeichert und in der Tabelle angezeigt.

---

### E1 — Globale Schnellsuche

**Ziel**: Jederzeit Spielernamen eingeben → direkt zum Profil navigieren, ohne zur Spielerliste zu wechseln.

**UI**: TextBox in der Sidebar unter den Nav-Buttons:

```
🔍 Spieler suchen...
[Dropdown mit passenden Namen erscheint]
```

**Live-Suche**: Filtert während der Eingabe, zeigt max. 8 Treffer im Dropdown.
Klick auf einen Eintrag → `NavigateToPlayerDetailCommand`.

**Datenquelle**: Spielerliste einmalig beim App-Start in `MainViewModel` laden und cachen.
Kein neuer Service-Aufruf pro Tastendruck.

**Abnahmekriterium**: 3 Buchstaben eingeben → passende Spieler erscheinen; Klick navigiert zur Detailseite.

---

### E3 — Statusbar

**Ziel**: Dauerhaft sichtbare Informationsleiste am unteren Rand.

**Inhalt**:

```
Zuletzt importiert: 02.04.2026 18:43  |  41 aktive Spieler  |  15 offene Posten  |  Gesamt offen: 1.234,50 €
```

**Datenquelle**:
- "Zuletzt importiert": neuester `ImportLog.ImportedAt`-Eintrag aus DB
- "Aktive Spieler": `Players.Count(p => p.IsActive)`
- "Offene Posten": Anzahl Spieler mit `TotalOpenCent > 0`
- "Gesamt offen": Summe aller offenen Beträge

**Update-Trigger**: Beim App-Start + nach jedem erfolgreichen Import.

**Implementierung**: Properties `StatusBarLastImport`, `StatusBarPlayerCount`, `StatusBarOpenCount`,
`StatusBarTotalOpen` direkt im `MainViewModel`. In `MainWindow.xaml` als feste `Border`
unterhalb des Haupt-`Grid`s.

**Abnahmekriterium**: Alle vier Felder korrekt; nach Import aktualisiert sich die Leiste.

---

## 3. Datenmodell-Änderungen

### 3.1 Neue Felder in bestehenden Modellen

| Modell | Feld | Typ | Default | Migration |
|--------|------|-----|---------|-----------|
| `Player` | `LastReminderDate` | `DateTime?` | null | `AddPlayerReminder` |
| `Player` | `LastReminderChannel` | `string?` | null | `AddPlayerReminder` |
| `Transaction` | `IsManual` | `bool` | false | `AddDirectPayment` |

### 3.2 Neuer Enum-Wert

| Enum | Wert | Bedeutung |
|------|------|-----------|
| `TransactionType` | `DirectPayment` | Manuell erfasste Direktzahlung |

### 3.3 Erweiterte DTOs (keine DB-Migration nötig)

| Klasse | Erweiterung |
|--------|-------------|
| `ImportResult` | `List<ImportError> Errors` |
| `PlayerDetail` | `LastReminderDate`, `LastReminderChannel` |
| `ImportError` | Neues DTO: `LineNumber`, `RawValue`, `Reason` |

---

## 4. Neue Service-Methoden (Ergänzungen in `IPlayerService`)

| Methode | Beschreibung |
|---------|-------------|
| `AddPunishmentAsync(int playerId, string reason, int amountCent, DateTime date)` | Strafe manuell anlegen |
| `AddDirectPaymentAsync(int playerId, int amountCent, DateTime date, string subject)` | Direktzahlung erfassen |
| `SaveReminderAsync(int playerId, DateTime date, string channel)` | Erinnerung protokollieren |
| `GetDistinctReasonsAsync()` | Bekannte Strafgründe für Dropdown |

---

## 5. Neue Dateien

| Datei | Typ | Beschreibung |
|-------|-----|-------------|
| `Views/DatePickerDialog.xaml` + `.cs` | Dialog | Wiederverwendbarer Datepicker |
| `Views/AddPunishmentDialog.xaml` + `.cs` | Dialog | Neue Strafe erfassen |
| `Views/AddDirectPaymentDialog.xaml` + `.cs` | Dialog | Direktzahlung erfassen |

---

## 6. Abnahmekriterien je Feature

| ID | Feature | Kriterium |
|----|---------|-----------|
| A1 | Strafe manuell | Neue Strafe → sofort im Strafen-Tab + Strafenstatistik sichtbar |
| A2 | Direktzahlung | Transaktion im Transaktionen-Tab; bleibt nach Re-Import erhalten |
| B1 | Erinnerung | Kanal wählen → Datum + Kanal gespeichert und angezeigt |
| B2 | Einzelrechnung | Text in Zwischenablage; MessageBox-Bestätigung erscheint |
| C1 | Saisonfilter | Saison wechseln → Dashboard und Spielerliste aktualisieren |
| D2 | Fehlerprotokoll | Fehlerhafter Import → Fehlerliste in ImportView sichtbar |
| D3 | Zahlungsdatum | Datum im Dialog → korrekt in DB; in Tabelle sichtbar |
| E1 | Schnellsuche | 3 Buchstaben → Treffer im Dropdown; Klick navigiert zum Profil |
| E3 | Statusbar | Vier Felder korrekt; Update nach Import |
