# Product Requirements Document (PRD) - Mannschaftskasse

## 1. Produktübersicht

### 1.1 Vision
Ein Windows-Desktop-Tool für den Kassenwart der HSG WBW Herren 2, das eine übersichtliche Verwaltung und Darstellung der Mannschaftsfinanzen ermöglicht. Die Anwendung ersetzt die unübersichtliche Finanzverwaltung in der SpielerPlus-App.

### 1.2 Zielgruppe
- Primär: Kassenwart der Mannschaft (einzelner Benutzer)
- Sekundär: Trainer/Vorstand zur Einsicht

### 1.3 Problemstellung
Die SpielerPlus-App bietet zwar eine Kassenverwaltung, ist aber:
- Unübersichtlich bei der Darstellung offener Beträge
- Schwierig bei der Nachverfolgung, wer was schuldet
- Nicht für dedizierte Finanzverwaltung konzipiert
- Ohne Gesamtübersicht/Dashboard

### 1.4 Lösung
Eine Desktop-Anwendung, die CSV-Exporte aus SpielerPlus importiert und in einer übersichtlichen, navigierbaren Oberfläche darstellt.

---

## 2. Datengrundlage

### 2.1 CSV-Exportformate aus SpielerPlus

Alle CSVs verwenden:
- **Encoding**: UTF-8 mit BOM
- **Trennzeichen**: Semikolon (`;`)
- **Textqualifizierer**: Doppelte Anführungszeichen (`"`) um jeden Wert
- **Beträge**: In Cent (Ganzzahl), z.B. `5000` = 50,00 EUR

#### 2.1.1 Beiträge (Dues)

**Dateiname-Muster**: `cashbox-dues-DD-MM-YYYY-HHmmss.csv`

| Spalte | Typ | Beschreibung | Beispiel |
|--------|-----|-------------|---------|
| `team_id` | String | Team-ID | `"298547"` |
| `team_name` | String | Teamname | `"HSG WBW Herren 2"` |
| `due_name` | String | Beitragsbezeichnung (max ~10 Zeichen, abgeschnitten) | `"Saison2526"`, `"Beitrag"`, `"Kostüm HSG"` |
| `due_created` | Datum (DD-MM-YYYY) | Erstellungsdatum des Beitrags | `"17-06-2021"` |
| `due_amount` | Integer (Cent) | Betrag in Cent | `"5000"` = 50,00 EUR |
| `due_currency` | String | Währung | `"EUR"` |
| `due_archived` | String | Archiviert? | `"YES"` oder `"NO"` |
| `user_id` | String | Spieler-ID in SpielerPlus | `"6174908"` |
| `username` | String | Spielername | `"Antonino Leto"` |
| `user_paid` | String | Zahlungsstatus | `"STATUS_PAID"`, `"STATUS_UNPAID"`, `"STATUS_EXEMPT"` |
| `user_payment_date` | Datum (YYYY-MM-DD) oder leer | Zahlungsdatum | `"2021-08-06"` oder `""` |
| `search_params` | String | SpielerPlus-interne Suchparameter | (wird ignoriert) |

**Bekannte Beitragstypen** (13 Typen, ~41 Spieler pro Typ = 533 Zeilen):
- `Beitrag`, `Beitrag 22`, `Saison2425`, `Saison2526`
- `Kleidung`, `Kostüm HSG`, `Aufwärmshi(rt)`, `Meistershi(rt)`
- `Mannschaft(sfahrt?)`, `Musikbox`
- `Xmas+1`, `XmasAktiv`, `XmasIntern`

**Besonderheiten**:
- Jeder Spieler hat für jeden Beitragstyp genau einen Eintrag
- `due_name` wird von SpielerPlus bei ~10 Zeichen abgeschnitten
- `STATUS_EXEMPT` = Spieler ist von diesem Beitrag befreit (z.B. weil er erst später dazukam)
- `user_payment_date` hat ein anderes Datumsformat als `due_created` (YYYY-MM-DD statt DD-MM-YYYY)
- Beträge reichen von 800 Cent (8,00 EUR) bis 5000 Cent (50,00 EUR)

#### 2.1.2 Strafen (Punishments)

**Dateiname-Muster**: `cashbox-punishments-DD-MM-YYYY-HHmmss.csv`

| Spalte | Typ | Beschreibung | Beispiel |
|--------|-----|-------------|---------|
| `team_id` | String | Team-ID | `"298547"` |
| `team_name` | String | Teamname | `"HSG WBW Herren 2"` |
| `penatly_created` | Datum (DD-MM-YYYY) | Datum der Strafe | `"31-03-2026"` |
| `penatly_user` | String | Spielername | `"Domenico Strollo"` |
| `penatly_reason` | String | Strafgrund | `"Getränke"`, `"zu spät Training"` |
| `penatly_archived` | String | Archiviert? | `"YES"` oder `"NO"` |
| `penatly_paid` | Datum (DD-MM-YYYY) oder leer | Bezahldatum (leer = offen) | `"01-02-2022"` oder `""` |
| `penatly_amount` | Integer (Cent) | Strafbetrag in Cent | `"150"` = 1,50 EUR |
| `penatly_currency` | String | Währung | `"EUR"` |
| `penatly_subject` | String | Betreff | (immer leer in den Daten) |
| `search_params` | String | SpielerPlus-interne Suchparameter | (wird ignoriert) |

**ACHTUNG**: SpielerPlus schreibt konsistent `penatly` statt `penalty` - dieser Tippfehler muss in allen Mappings exakt übernommen werden!

**Bekannte Strafgründe** (18 Gründe, 2208 Zeilen, ~39 Spieler):

| Grund | Typischer Betrag | Beschreibung |
|-------|-----------------|-------------|
| `Getränke` | 1,50 EUR | Getränke mitbringen vergessen |
| `zu spät Training` | ? | Zu spät zum Training |
| `zu spät Spiel` | 10,00 EUR | Zu spät zum Spiel |
| `Trickwurf` | 2,50 EUR | Trickwurf im Spiel |
| `Dienst vergessen` | 25,00 EUR | Dienst (z.B. Thekendienst) vergessen |
| `Unentschuldigt Training` | ? | Training ohne Abmeldung verpasst |
| `Handynutzung` | ? | Handynutzung in der Kabine |
| `Utensilien vergessen` | ? | Sportutensilien vergessen |
| `Zeitstrafe Meckern` | ? | Zeitstrafe wegen Meckerns im Spiel |
| `30. Tor` | 0,00 EUR | 30. Tor (symbolisch, kein Betrag) |
| `Werfer 30. Tor entschied` | ? | Werfer des entscheidenden 30. Tors |
| `Foto in den Medien` | ? | Foto in Medien veröffentlicht |
| `Tape` | ? | Tape-Nutzung |
| `Bier/Limo` | ? | Getränke-Strafe |
| `Appler` | ? | Apfelwein-Strafe |
| `Geschenk` | ? | Geschenk-bezogene Strafe |
| `Guthaben` | ? | Guthaben-Verrechnung |
| `Guthaben Rest` | ? | Restguthaben |

**Besonderheiten**:
- **Keine eindeutige ID**: Ein Spieler kann am selben Tag mehrfach die gleiche Strafe erhalten (z.B. 3x Getränke am 31.03.2026)
- **Keine `user_id`**: Spieler werden nur über den Namen identifiziert
- `penatly_subject` ist in allen Datensätzen leer
- `penatly_paid` enthält ein Datum wenn bezahlt, ist leer wenn offen
- Manche Strafen haben 0 Cent Betrag (z.B. "30. Tor")

#### 2.1.3 Transaktionen

**Dateiname-Muster**: `cashbox-transactions-DD-MM-YYYY-HHmmss.csv`

| Spalte | Typ | Beschreibung | Beispiel |
|--------|-----|-------------|---------|
| `team_id` | String | Team-ID | `"298547"` |
| `team_name` | String | Teamname | `"HSG WBW Herren 2"` |
| `transaction_date` | Datum (DD-MM-YYYY) | Transaktionsdatum | `"24-03-2026"` |
| `transaction_amount` | Integer (Cent) | Betrag (kann negativ sein bei Storno) | `"5000"` = 50,00 EUR |
| `transaction_currency` | String | Währung | `"EUR"` |
| `transaction_subject` | String | Betreff mit Spieler und Grund | `"Beiträge: Heiko Rademacher (Kostüm HSG)"` |
| `balance_total` | Integer (Cent) | Gesamtkontostand | `"1505740"` = 15.057,40 EUR |
| `balance_filtered` | Integer (Cent) | Gefilterter Kontostand | (identisch mit balance_total) |
| `search_params` | String | SpielerPlus-interne Suchparameter | (wird ignoriert) |

**Subject-Formate** (müssen per Regex geparst werden):

| Format | Regex-Pattern | Typ |
|--------|--------------|-----|
| `Beiträge: {Name} ({Grund})` | `^Beiträge:\s+(.+?)\s+\((.+)\)$` | Due |
| `Strafen: {Name} ({Grund})` | `^Strafen:\s+(.+?)\s+\((.+)\)$` | Punishment |
| `Storno Strafe: {Name} ({Grund})` | `^Storno Strafe:\s+(.+?)\s+\((.+)\)$` | Reversal |
| `Getränke ({Name})` | Sonderformat | Other |
| Sonstiges | kein Match | Other |

**Besonderheiten**:
- Storno-Transaktionen haben negative Beträge
- `balance_total` und `balance_filtered` sind in allen Zeilen identisch
- Manche Subjects folgen keinem der Standardformate (z.B. "Getränke (Nick)")
- 2735 Zeilen insgesamt

### 2.2 Spieler-Zusammenführung

Die Spieler kommen aus zwei Quellen:
- **Dues-CSV**: Hat `user_id` (eindeutige SpielerPlus-ID) und `username`
- **Punishments-CSV**: Hat nur `penatly_user` (Name, keine ID)
- **Transactions-CSV**: Hat nur den Namen im Subject (wird beim Parsen extrahiert)

**Zusammenführungsstrategie**: Exakter String-Vergleich auf dem Namen. Analyse der Daten zeigt, dass alle Namen in Dues und Punishments identisch sind (keine Abweichungen, keine Umlaute-Probleme). 2 Spieler kommen nur in Dues vor (Dominik Reinosch, Marc Schymalla).

---

## 3. Funktionale Anforderungen

### 3.1 Dashboard

#### 3.1.1 Gesamtübersicht (Kennzahl-Karten)

Es werden drei Kennzahl-Karten oben angezeigt:

| Karte | Berechnung | Beschreibung |
|-------|-----------|-------------|
| **Offen** | Summe(unpaid Dues.AmountCent) + Summe(unpaid Punishments.AmountCent) | Gesamtbetrag aller offenen Posten |
| **Bezahlt** | Summe(paid Dues.AmountCent) + Summe(paid Punishments.AmountCent) | Gesamtbetrag aller bezahlten Posten |
| **Befreit** | Summe(exempt Dues.AmountCent) | Gesamtbetrag der Befreiungen (nur bei Beiträgen) |

#### 3.1.2 Aufschlüsselung nach Typ

Unterhalb der Karten werden zwei Bereiche gezeigt:

**Beiträge**:
- Offen: Summe aller unpaid Dues
- Bezahlt: Summe aller paid Dues
- Befreit: Summe aller exempt Dues

**Strafen**:
- Offen: Summe aller Punishments ohne PaidDate
- Bezahlt: Summe aller Punishments mit PaidDate

#### 3.1.3 Top-Schuldner-Liste

DataGrid mit den 10 Spielern mit den höchsten offenen Beträgen:

| Spalte | Beschreibung |
|--------|-------------|
| Name | Spielername |
| Offen (Beiträge) | Summe offener Beiträge in EUR |
| Offen (Strafen) | Summe offener Strafen in EUR |
| Gesamt offen | Summe beider offener Beträge |

Sortiert nach "Gesamt offen" absteigend. Klick auf eine Zeile navigiert zur Spieler-Detailseite.

#### 3.1.4 Datenaktualisierung

- Dashboard-Daten werden beim Navigieren zur Dashboard-View geladen
- Nach einem CSV-Import wird das Dashboard automatisch aktualisiert, wenn man dorthin navigiert

---

### 3.2 CSV-Import

#### 3.2.1 Dateiauswahl

- Button "Datei auswählen" öffnet einen Windows OpenFileDialog
- Filter: `CSV-Dateien (*.csv)|*.csv`
- Nach Auswahl wird der Dateipfad angezeigt

#### 3.2.2 Dateityp-Erkennung

Nach Dateiauswahl wird automatisch der CSV-Typ erkannt:
1. Erste Zeile (Header) der Datei lesen
2. Anhand eindeutiger Spalten den Typ bestimmen:
   - Header enthält `due_name` → Beiträge
   - Header enthält `penatly_created` → Strafen
   - Header enthält `transaction_date` → Transaktionen
3. Erkannter Typ wird dem Benutzer angezeigt (z.B. "Erkannter Typ: Beiträge")
4. Bei unbekanntem Header wird eine Fehlermeldung angezeigt

#### 3.2.3 Import-Ausführung

- Button "Import starten" startet den Import
- Während des Imports:
  - Button wird deaktiviert
  - Status-Text zeigt Fortschritt (z.B. "Importiere Zeile 234/533...")
- Nach dem Import:
  - Erfolgsmeldung mit Statistik: "533 Datensätze importiert. 41 Spieler (3 neu angelegt)."
  - ImportLog wird in die Datenbank geschrieben

#### 3.2.4 Import-Logik pro Typ

**Beiträge (Dues)**:
1. CSV parsen mit CsvHelper (Semikolon-Trennzeichen, UTF-8 BOM)
2. Für jeden Datensatz:
   a. Spieler suchen (Name) oder neu anlegen (Name + ExternalUserId)
   b. Wenn Spieler existiert aber noch keine ExternalUserId hat → aktualisieren
   c. Due suchen (PlayerId + DueName) oder neu anlegen
   d. Due-Felder aktualisieren (Amount, Status, PaymentDate, Archived)
3. Alle Änderungen speichern
4. Zähler: importiert, übersprungen, neu angelegte Spieler

**Strafen (Punishments)**:
1. CSV parsen
2. Alle bestehenden Punishments aus der Datenbank löschen (Delete + Reinsert Strategie)
3. Für jeden Datensatz:
   a. Spieler suchen (Name) oder neu anlegen
   b. Neuen Punishment-Datensatz anlegen
4. Alle Änderungen speichern

**Transaktionen (Transactions)**:
1. CSV parsen
2. Alle bestehenden Transactions aus der Datenbank löschen
3. Für jeden Datensatz:
   a. Subject mit Regex parsen → Typ, Spielername, Grund extrahieren
   b. Wenn Spielername erkannt → Spieler zuordnen (PlayerId setzen)
   c. Neuen Transaction-Datensatz anlegen
4. Alle Änderungen speichern

#### 3.2.5 Import-Historie

Unterhalb des Import-Bereichs wird eine Tabelle mit allen bisherigen Imports angezeigt:

| Spalte | Beschreibung |
|--------|-------------|
| Datum | Zeitpunkt des Imports |
| Datei | Dateiname (ohne Pfad) |
| Typ | Beiträge / Strafen / Transaktionen |
| Datensätze | Anzahl importierter Zeilen |

Sortiert nach Datum absteigend (neuester Import oben).

#### 3.2.6 Re-Import-Verhalten

- **Dues**: Upsert-Logik - bestehende Einträge werden aktualisiert, neue hinzugefügt
- **Punishments**: Delete + Reinsert - alle alten Einträge werden gelöscht und aus der CSV neu eingefügt
- **Transactions**: Delete + Reinsert - alle alten Einträge werden gelöscht und aus der CSV neu eingefügt
- In jedem Fall: Spieler werden nie gelöscht, nur neu angelegt oder aktualisiert

---

### 3.3 Spielerverwaltung (Liste)

#### 3.3.1 Spielerliste

DataGrid mit allen Spielern und ihren Finanzkennzahlen:

| Spalte | Beschreibung | Sortierbar |
|--------|-------------|-----------|
| Name | Spielername | Ja (alphabetisch) |
| Offen (Beiträge) | Summe offener Beiträge in EUR | Ja |
| Offen (Strafen) | Summe offener Strafen in EUR | Ja |
| Bezahlt (Beiträge) | Summe bezahlter Beiträge in EUR | Ja |
| Bezahlt (Strafen) | Summe bezahlter Strafen in EUR | Ja |
| Gesamt offen | Summe aller offenen Posten | Ja |

- Standard-Sortierung: Name alphabetisch
- Klick auf Spaltenheader wechselt Sortierung
- Doppelklick auf Zeile → Navigation zur Spieler-Detailseite

#### 3.3.2 Suchfunktion

- Textfeld oberhalb der Tabelle
- Filtert die Liste in Echtzeit während der Eingabe (Substring-Suche im Namen, case-insensitive)
- Leeres Suchfeld zeigt alle Spieler

#### 3.3.3 Zusammenfassung

Unterhalb der Tabelle oder in einem Header-Bereich:
- Anzahl angezeigter Spieler / Gesamtzahl (z.B. "12 / 41 Spieler")

---

### 3.4 Spieler-Detailseite

#### 3.4.1 Navigation

- "Zurück"-Button oben links → Navigation zurück zur Spielerliste
- Spielername wird als Seitenüberschrift angezeigt

#### 3.4.2 Zusammenfassung

Oben auf der Seite, zwei Kennzahlen:
- **Offen gesamt**: Summe aller offenen Beiträge + offenen Strafen
- **Bezahlt gesamt**: Summe aller bezahlten Beiträge + bezahlten Strafen

#### 3.4.3 Beiträge-Sektion

Überschrift: "Beiträge (X Einträge)"

DataGrid mit allen Beiträgen des Spielers:

| Spalte | Beschreibung |
|--------|-------------|
| Beitrag | Name des Beitrags (due_name) |
| Betrag | Betrag in EUR |
| Status | "Bezahlt" / "Offen" / "Befreit" (farblich markiert: grün/rot/grau) |
| Bezahlt am | Zahlungsdatum oder "-" |
| Erstellt am | Erstellungsdatum des Beitrags |
| Archiviert | "Ja" / "Nein" |

Sortiert nach Erstellungsdatum absteigend.

#### 3.4.4 Strafen-Sektion

Überschrift: "Strafen (X Einträge)"

DataGrid mit allen Strafen des Spielers:

| Spalte | Beschreibung |
|--------|-------------|
| Datum | Datum der Strafe |
| Grund | Strafgrund (z.B. "Getränke", "zu spät Training") |
| Betrag | Betrag in EUR |
| Bezahlt | "Ja" (mit Datum) / "Nein" (farblich: grün/rot) |
| Archiviert | "Ja" / "Nein" |

Sortiert nach Datum absteigend (neueste zuerst).

#### 3.4.5 Transaktionen-Sektion

Überschrift: "Transaktionen (X Einträge)"

DataGrid mit allen Transaktionen des Spielers:

| Spalte | Beschreibung |
|--------|-------------|
| Datum | Transaktionsdatum |
| Betreff | Vollständiger Subject-Text |
| Typ | "Beitrag" / "Strafe" / "Storno" / "Sonstiges" |
| Betrag | Betrag in EUR (mit +/- Vorzeichen) |

Sortiert nach Datum absteigend.

---

## 4. Nicht-funktionale Anforderungen

### 4.1 Performance
- Import von 2735 Transaktionen soll unter 5 Sekunden dauern
- UI darf während des Imports nicht einfrieren (async/await)
- Dashboard-Berechnung unter 1 Sekunde

### 4.2 Datenhaltung
- SQLite-Datenbankdatei im Anwendungsverzeichnis
- Datenbank wird beim ersten Start automatisch erstellt (EF Core Migrations)
- Keine manuelle Datenbankinstallation nötig

### 4.3 Fehlerbehandlung
- Ungültige CSV-Dateien: Fehlermeldung mit Hinweis auf erwartet Format
- Leere CSV-Dateien: Hinweis "Datei enthält keine Daten"
- Encoding-Probleme: UTF-8 BOM wird unterstützt
- Fehlende Pflichtfelder in CSV: Zeile überspringen, Warnung in Status

### 4.4 Benutzerfreundlichkeit
- Deutsche Benutzeroberfläche
- Beträge immer als Euro mit 2 Dezimalstellen und €-Zeichen (z.B. "50,00 €")
- Datum im deutschen Format (TT.MM.JJJJ)
- Farbkodierung: Grün = bezahlt, Rot = offen, Grau = befreit

---

## 5. Datenmodell (EF Core Entities)

### 5.1 Übersicht

```
Player (1) ──── (*) Due
Player (1) ──── (*) Punishment
Player (0..1) ── (*) Transaction
ImportLog (standalone)
```

### 5.2 Entity: Player

| Feld | Typ | Constraint | Beschreibung |
|------|-----|-----------|-------------|
| `Id` | int | PK, Auto-Increment | Interne ID |
| `ExternalUserId` | string? | Index | SpielerPlus user_id (nur aus Dues) |
| `Name` | string | Required, Unique-Index | Spielername |

### 5.3 Entity: Due

| Feld | Typ | Constraint | Beschreibung |
|------|-----|-----------|-------------|
| `Id` | int | PK, Auto-Increment | Interne ID |
| `PlayerId` | int | FK → Player, Teil von Unique-Index | Spieler-Referenz |
| `DueName` | string | Required, Teil von Unique-Index | Beitragsbezeichnung |
| `CreatedDate` | DateTime | Required | Erstellungsdatum |
| `AmountCent` | int | Required | Betrag in Cent |
| `Currency` | string | Required, Default "EUR" | Währung |
| `IsArchived` | bool | Required | Archiviert? |
| `PaymentStatus` | PaymentStatus (Enum) | Required | Paid/Unpaid/Exempt |
| `PaymentDate` | DateTime? | Nullable | Zahlungsdatum |

**Unique-Constraint**: `(PlayerId, DueName)` - ein Spieler kann jeden Beitrag nur einmal haben.

### 5.4 Entity: Punishment

| Feld | Typ | Constraint | Beschreibung |
|------|-----|-----------|-------------|
| `Id` | int | PK, Auto-Increment | Interne ID |
| `PlayerId` | int | FK → Player, Index | Spieler-Referenz |
| `CreatedDate` | DateTime | Required | Datum der Strafe |
| `Reason` | string | Required | Strafgrund |
| `IsArchived` | bool | Required | Archiviert? |
| `PaidDate` | DateTime? | Nullable | Bezahldatum (null = offen) |
| `AmountCent` | int | Required | Betrag in Cent |
| `Currency` | string | Required, Default "EUR" | Währung |

**Kein Unique-Constraint**: Gleiche Strafe kann am selben Tag mehrfach vorkommen.

### 5.5 Entity: Transaction

| Feld | Typ | Constraint | Beschreibung |
|------|-----|-----------|-------------|
| `Id` | int | PK, Auto-Increment | Interne ID |
| `PlayerId` | int? | FK → Player (nullable), Index | Spieler-Referenz (null bei Sondertransaktionen) |
| `TransactionDate` | DateTime | Required, Index | Transaktionsdatum |
| `AmountCent` | int | Required | Betrag in Cent (negativ bei Storno) |
| `Currency` | string | Required, Default "EUR" | Währung |
| `Subject` | string | Required | Vollständiger Betreff |
| `Type` | TransactionType (Enum) | Required | Due/Punishment/Reversal/Other |
| `ReferenceName` | string? | Nullable | Aus Subject extrahierter Spielername |
| `ReferenceReason` | string? | Nullable | Aus Subject extrahierter Grund |
| `BalanceTotal` | int | Required | Kontostand in Cent |

### 5.6 Entity: ImportLog

| Feld | Typ | Constraint | Beschreibung |
|------|-----|-----------|-------------|
| `Id` | int | PK, Auto-Increment | Interne ID |
| `ImportedAt` | DateTime | Required | Zeitpunkt des Imports |
| `FileName` | string | Required | Dateiname |
| `FileType` | string | Required | "Dues" / "Punishments" / "Transactions" |
| `RecordsImported` | int | Required | Anzahl importierter Datensätze |
| `RecordsSkipped` | int | Required | Anzahl übersprungener Datensätze |

### 5.7 Enums

```csharp
public enum PaymentStatus { Unpaid, Paid, Exempt }
public enum TransactionType { Due, Punishment, Reversal, Other }
public enum CsvFileType { Dues, Punishments, Transactions }
```

---

## 6. UI-Spezifikation

### 6.1 MainWindow Layout

```
+---------------------------------------------------------------+
|  Mannschaftskasse                                    [_][□][X] |
+---------------+-----------------------------------------------+
|               |                                               |
|  NAVIGATION   |                                               |
|               |                                               |
|  [Dashboard]  |         CONTENT AREA                          |
|               |                                               |
|  [Spieler]    |         (wechselt je nach Navigation)         |
|               |                                               |
|  [Import]     |                                               |
|               |                                               |
|               |                                               |
|               |                                               |
+---------------+-----------------------------------------------+
```

- **Sidebar**: ~200px breit, dunkler Hintergrund
- **Navigation-Buttons**: Vertikal gestapelt, aktiver Button hervorgehoben
- **Content Area**: Füllt den restlichen Platz, zeigt die aktive View
- **Fenster**: Standard-Größe 1280x800, resizable, Minimum 800x600

### 6.2 DashboardView

```
+-----------------------------------------------+
|  Dashboard                                     |
+-----------------------------------------------+
|                                               |
|  ┌────────────┐ ┌────────────┐ ┌────────────┐|
|  │   OFFEN    │ │  BEZAHLT   │ │  BEFREIT   │|
|  │            │ │            │ │            │|
|  │ 1.234,00 € │ │ 5.678,00 € │ │   456,00 € │|
|  └────────────┘ └────────────┘ └────────────┘|
|                                               |
|  ┌──────────────────┐ ┌──────────────────┐   |
|  │    BEITRÄGE      │ │    STRAFEN       │   |
|  │ Offen:  800,00 € │ │ Offen:  434,00 € │   |
|  │ Bezahlt: 3.200 € │ │ Bezahlt: 2.478 € │   |
|  │ Befreit:  456 €  │ │                  │   |
|  └──────────────────┘ └──────────────────┘   |
|                                               |
|  Top 10 - Offene Beträge                      |
|  ┌──────────────────────────────────────────┐|
|  │ # │ Name          │Beiträge│Strafen│Ges. ││
|  │ 1 │ Max Muster    │ 350 €  │ 12 €  │362 €││
|  │ 2 │ John Doe      │ 200 €  │ 45 €  │245 €││
|  │...│ ...           │  ...   │ ...   │ ... ││
|  └──────────────────────────────────────────┘|
+-----------------------------------------------+
```

### 6.3 PlayerListView

```
+-----------------------------------------------+
|  Spieler                                       |
+-----------------------------------------------+
|  Suche: [________________________]   12 / 41  |
|                                               |
|  ┌──────────────────────────────────────────┐|
|  │ Name          │Off.B│Off.S│Bez.B│Bez.S│Ges.││
|  │───────────────│─────│─────│─────│─────│────││
|  │ Alex Claus    │50 € │12 € │  0 €│ 8 € │62 €││
|  │ Dennis Hirsch │ 0 € │45 € │250 €│30 € │45 €││
|  │ ...           │ ... │ ... │ ... │ ... │ ...││
|  └──────────────────────────────────────────┘|
+-----------------------------------------------+
```

### 6.4 PlayerDetailView

```
+-----------------------------------------------+
|  [< Zurück]  Dennis Hirsch                     |
+-----------------------------------------------+
|  ┌──────────────┐  ┌──────────────┐           |
|  │ OFFEN        │  │ BEZAHLT      │           |
|  │ 45,00 €      │  │ 230,00 €     │           |
|  └──────────────┘  └──────────────┘           |
|                                               |
|  ── Beiträge (13) ──────────────────────────  |
|  ┌──────────────────────────────────────────┐|
|  │Beitrag    │Betrag │Status  │Bez.am│Erst. ││
|  │Saison2526 │50,00 €│Bezahlt │06.11.│17.06.││
|  │Kostüm HSG │15,45 €│Offen   │  -   │01.09.││
|  └──────────────────────────────────────────┘|
|                                               |
|  ── Strafen (28) ───────────────────────────  |
|  ┌──────────────────────────────────────────┐|
|  │Datum   │Grund         │Betrag │Bezahlt  ││
|  │26.03.26│Getränke      │1,50 € │Nein     ││
|  │18.03.26│Getränke      │1,50 € │06.03.26 ││
|  └──────────────────────────────────────────┘|
|                                               |
|  ── Transaktionen (15) ─────────────────────  |
|  ┌──────────────────────────────────────────┐|
|  │Datum   │Betreff          │Typ    │Betrag ││
|  │24.03.26│Kostüm HSG       │Beitrag│+15,45€││
|  │18.03.26│Getränke          │Strafe │+1,50 €││
|  └──────────────────────────────────────────┘|
+-----------------------------------------------+
```

### 6.5 ImportView

```
+-----------------------------------------------+
|  Import                                        |
+-----------------------------------------------+
|                                               |
|  [Datei auswählen...]                         |
|                                               |
|  Datei: cashbox-dues-02-04-2026-084029.csv    |
|  Erkannter Typ: Beiträge                      |
|                                               |
|  [Import starten]                             |
|                                               |
|  ┌─────────────────────────────────────────┐ |
|  │ ✓ 533 Datensätze importiert.            │ |
|  │   41 Spieler (3 neu angelegt)           │ |
|  └─────────────────────────────────────────┘ |
|                                               |
|  ── Import-Historie ────────────────────────  |
|  ┌──────────────────────────────────────────┐|
|  │Datum        │Datei              │Typ │Anz.││
|  │02.04. 08:45 │cashbox-dues-...   │Dues│ 533││
|  │01.04. 19:20 │cashbox-punish-... │Pun.│2208││
|  └──────────────────────────────────────────┘|
+-----------------------------------------------+
```

### 6.6 Farbschema und Styling

| Element | Farbe | Verwendung |
|---------|-------|-----------|
| Sidebar-Hintergrund | #2D3748 (Dunkelgrau-Blau) | Navigation |
| Sidebar-Text | #FFFFFF | Navigations-Buttons |
| Sidebar-Aktiv | #4A90D9 (Blau) | Aktiver Navigation-Button |
| Bezahlt/Positiv | #48BB78 (Grün) | Bezahlt-Status, positive Beträge |
| Offen/Negativ | #F56565 (Rot) | Offener Status, hervorgehobene Schulden |
| Befreit/Neutral | #A0AEC0 (Grau) | Befreit-Status |
| Karten-Hintergrund | #FFFFFF | Kennzahl-Karten |
| Karten-Rahmen | #E2E8F0 (Hellgrau) | Karten-Border |
| Content-Hintergrund | #F7FAFC (Fast-Weiß) | Hauptbereich |
| Text | #2D3748 | Standard-Schrift |
| Text-Sekundär | #718096 | Beschriftungen, Hinweise |

---

## 7. Technische Implementierungsdetails

### 7.1 NuGet-Packages

```xml
<ItemGroup>
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.*">
        <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="CsvHelper" Version="33.*" />
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.*" />
</ItemGroup>
```

### 7.2 CSV-Parsing-Konfiguration

```csharp
var config = new CsvConfiguration(CultureInfo.InvariantCulture)
{
    Delimiter = ";",
    HasHeaderRecord = true,
    Encoding = new UTF8Encoding(true),
    Mode = CsvMode.RFC4180
};
```

### 7.3 Transaction-Subject-Parsing

```
Regex-Pattern: ^(Beiträge|Strafen|Storno Strafe):\s+(.+?)\s+\((.+)\)$
Gruppe 1: Typ-Prefix
Gruppe 2: Spielername
Gruppe 3: Grund/Referenz

Sonderfälle die nicht matchen → TransactionType.Other, PlayerId = null
```

### 7.4 Datumsformat-Behandlung

| CSV-Feld | Format | Parse-Methode |
|----------|--------|--------------|
| `due_created` | DD-MM-YYYY | `DateTime.ParseExact(value, "dd-MM-yyyy", ...)` |
| `user_payment_date` | YYYY-MM-DD | `DateTime.ParseExact(value, "yyyy-MM-dd", ...)` |
| `penatly_created` | DD-MM-YYYY | `DateTime.ParseExact(value, "dd-MM-yyyy", ...)` |
| `penatly_paid` | DD-MM-YYYY | `DateTime.ParseExact(value, "dd-MM-yyyy", ...)` |
| `transaction_date` | DD-MM-YYYY | `DateTime.ParseExact(value, "dd-MM-yyyy", ...)` |

### 7.5 MVVM-Navigation

```
MainViewModel
├── CurrentView: ObservableObject (eine der folgenden Views)
├── NavigateToDashboard → setzt CurrentView = DashboardViewModel
├── NavigateToPlayers → setzt CurrentView = PlayerListViewModel
├── NavigateToImport → setzt CurrentView = ImportViewModel
└── NavigateToPlayerDetail(id) → setzt CurrentView = PlayerDetailViewModel

MainWindow.xaml:
<ContentControl Content="{Binding CurrentView}">
    <ContentControl.Resources>
        <DataTemplate DataType="{x:Type vm:DashboardViewModel}">
            <views:DashboardView />
        </DataTemplate>
        <!-- ... für jeden ViewModel-Typ -->
    </ContentControl.Resources>
</ContentControl>
```
