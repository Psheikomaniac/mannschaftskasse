# Mannschaftskasse

Finanzverwaltung für die Mannschaftskasse der HSG WBW Herren 2.

## Problemstellung

Die SpielerPlus-App bietet zwar eine Kassenverwaltung, aber die Übersicht über offene Beiträge, Strafen und Zahlungen ist schwierig und unübersichtlich. Als Kassenwart braucht man ein dediziertes Tool, das:

- Auf einen Blick zeigt, wer was schuldet
- Die Finanzsituation der Mannschaft übersichtlich darstellt
- CSV-Exporte aus SpielerPlus verarbeiten kann
- Detaillierte Spieler-Informationen bereitstellt

## Features (POC)

- **Dashboard**: Gesamtübersicht über offene und bezahlte Beträge, aufgeschlüsselt nach Beiträgen und Strafen, Top-Schuldner-Liste
- **CSV-Import**: Import der drei SpielerPlus-Exporttypen (Beiträge, Strafen, Transaktionen) mit automatischer Dateityp-Erkennung
- **Spielerverwaltung**: Liste aller Spieler mit Zusammenfassung der offenen/bezahlten Beträge, Suchfunktion
- **Spieler-Detailansicht**: Alle Beiträge, Strafen und Transaktionen eines Spielers auf einer Seite

## Tech-Stack

| Technologie | Zweck |
|---|---|
| .NET 8 / WPF | Windows-Desktop-Anwendung |
| SQLite (EF Core) | Lokale Datenspeicherung |
| CommunityToolkit.Mvvm | MVVM-Pattern |
| CsvHelper | CSV-Parsing |

## Voraussetzungen

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Schnellstart

```bash
# Repository klonen
git clone <repo-url>
cd mannschaftskasse

# Projekt bauen
dotnet build src/Mannschaftskasse/Mannschaftskasse.csproj

# Anwendung starten
dotnet run --project src/Mannschaftskasse/Mannschaftskasse.csproj
```

## CSV-Daten

Die Anwendung verarbeitet drei CSV-Exporttypen aus SpielerPlus:

| Datei | Inhalt | Beispiel-Dateiname |
|---|---|---|
| Beiträge (Dues) | Saisonbeiträge, Kleidung, Sonderbeiträge | `cashbox-dues-*.csv` |
| Strafen (Punishments) | Getränke, Verspätungen, Vergehen | `cashbox-punishments-*.csv` |
| Transaktionen | Alle Zahlungseingänge | `cashbox-transactions-*.csv` |

CSV-Dateien werden **nicht** ins Repository committet (`.gitignore`), da sie echte Spielerdaten enthalten.

## Projektstruktur

```
mannschaftskasse/
├── docs/                          # Dokumentation
│   ├── FAHRPLAN.md               # Implementierungs-Roadmap
│   └── PRD.md                    # Product Requirements Document
├── src/
│   └── Mannschaftskasse/         # WPF-Anwendung
│       ├── Models/               # EF Core Entities
│       ├── Data/                 # DbContext, Migrations
│       ├── Services/             # Business-Logik
│       ├── ViewModels/           # MVVM ViewModels
│       ├── Views/                # XAML Views
│       ├── Converters/           # WPF Value Converters
│       └── Resources/            # Styles, Ressourcen
├── data/                         # CSV-Dateien (nicht im Repo)
├── CLAUDE.md                     # Regeln für Claude Code
└── README.md                     # Diese Datei
```

## Lizenz

Privates Projekt - nicht zur Weitergabe bestimmt.
