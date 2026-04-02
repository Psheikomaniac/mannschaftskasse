# CLAUDE.md - Mannschaftskasse

## Projekt

WPF-Desktop-Anwendung (.NET 8) zur Finanzverwaltung einer Handball-Mannschaftskasse. Importiert CSV-Daten aus SpielerPlus und stellt sie übersichtlich dar.

## Dokumentation

- `docs/FAHRPLAN.md` — Implementierungsphasen und Meilensteine
- `docs/PRD.md` — Vollständiges Product Requirements Document mit allen Details zu Datenformaten, UI-Spezifikation und Entities

---

## Git-Regeln

### Commits
- **Conventional Commits** verwenden: `feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `style:`, `test:`
- Commit-Messages auf **Deutsch** schreiben
- Eine logische Änderung pro Commit — kein Mischmasch aus Features und Refactoring
- Erst committen, wenn der Build erfolgreich ist (`dotnet build` ohne Fehler)
- Niemals `.db`-Dateien, CSV-Daten oder Secrets committen

### Branches
- `main` — stabiler Stand, immer lauffähig
- Feature-Branches: `feature/<beschreibung>` (z.B. `feature/csv-import`)
- Bugfix-Branches: `fix/<beschreibung>`

### Reihenfolge
1. Feature auf Branch entwickeln
2. Bauen und testen
3. Commit mit aussagekräftiger Message
4. Bei Bedarf nach `main` mergen

---

## C# / .NET Best Practices

### Allgemein
- **C# 12** Features nutzen (primary constructors, collection expressions, raw string literals)
- **Nullable Reference Types** aktiviert lassen (`<Nullable>enable</Nullable>`) und konsequent nutzen
- `var` verwenden, wenn der Typ aus dem Kontext klar ersichtlich ist
- Expression-bodied Members für einzeilige Methoden und Properties
- `sealed` für Klassen die nicht vererbt werden sollen
- Keine `public` Fields — immer Properties verwenden
- `string.Empty` statt `""`
- Immer `StringComparison.OrdinalIgnoreCase` bei String-Vergleichen die case-insensitive sein sollen

### Naming Conventions
- **PascalCase**: Klassen, Methoden, Properties, Events, Enums, Namespaces
- **camelCase**: Lokale Variablen, Parameter
- **_camelCase**: Private Fields (mit Underscore-Prefix)
- **I-Prefix**: Interfaces (`IPlayerService`)
- **Async-Suffix**: Für async Methoden (`LoadPlayersAsync`)
- Keine Abkürzungen — `playerService` statt `plrSvc`
- Keine ungarische Notation

### Async/Await
- UI-Operationen **immer async** — die UI darf nie einfrieren
- `async Task` statt `async void` (Ausnahme: Event-Handler)
- `ConfigureAwait(false)` in Service-Methoden (nicht in ViewModels)
- Keine `.Result` oder `.Wait()` Aufrufe — immer `await`

### MVVM Pattern
- **CommunityToolkit.Mvvm** verwenden (Source Generators)
- `[ObservableProperty]` für bindbare Properties
- `[RelayCommand]` für Commands
- ViewModels erben von `ObservableObject`
- Kein Code-Behind in Views (außer Constructor mit `InitializeComponent()`)
- Keine direkte Referenz von Views in ViewModels
- DataTemplates für ViewModel→View Mapping

### Entity Framework Core
- **DbContext Lifetime**: Transient (neuer Context pro Operation) oder Scoped
- **Async** Methoden verwenden (`ToListAsync()`, `SaveChangesAsync()`)
- **No Tracking** für reine Lese-Queries (`.AsNoTracking()`)
- Explizite `.Include()` statt Lazy Loading
- Migrations für Schema-Änderungen — nie die DB manuell ändern
- Beträge als `int` (Cent) speichern — nie als `decimal` oder `float`

### Fehlerbehandlung
- Exceptions nur für unerwartete Fehler, nicht für Flow-Control
- `try-catch` nur wo man die Exception sinnvoll behandeln kann
- In Services: Exceptions werfen lassen (ViewModel fängt)
- In ViewModels: Exceptions fangen und als Status-Message anzeigen
- Keine leeren `catch`-Blöcke

### Dependency Injection
- Alle Services als Interface + Implementierung (`IPlayerService` → `PlayerService`)
- Registration in `App.xaml.cs` (Composition Root)
- Constructor Injection — keine Service Locator Pattern
- `AddTransient` für Services und ViewModels
- `AddDbContext` für EF Core

---

## Projektspezifische Regeln

### Beträge
- **Intern immer in Cent** (int) — nie in Euro umrechnen in der Business-Logik
- Umrechnung Cent → Euro nur in der UI-Schicht (via `CentToEuroConverter`)
- Format: deutsches Locale (`1.234,56 €`)

### CSV-Import
- SpielerPlus schreibt `penatly` statt `penalty` — diesen Typo in allen Mappings exakt übernehmen
- Alle CSVs: UTF-8 BOM, Semikolon-getrennt, Werte in Anführungszeichen
- Datumsformat beachten: `due_created` = DD-MM-YYYY, `user_payment_date` = YYYY-MM-DD
- `search_params`-Spalte immer ignorieren
- `penatly_subject`-Spalte ist immer leer — ignorieren

### Spieler-Matching
- Spieler werden über den **exakten Namen** zusammengeführt (case-sensitive)
- `ExternalUserId` kommt nur aus der Dues-CSV
- Spieler werden nie gelöscht, nur neu angelegt oder aktualisiert

### Re-Import
- **Dues**: Upsert (PlayerId + DueName ist der natürliche Key)
- **Punishments**: Delete all + Reinsert (keine natürliche eindeutige ID)
- **Transactions**: Delete all + Reinsert (keine natürliche eindeutige ID)

---

## Build und Run

```bash
# Projekt bauen
dotnet build src/Mannschaftskasse/Mannschaftskasse.csproj

# Projekt starten
dotnet run --project src/Mannschaftskasse/Mannschaftskasse.csproj

# EF Core Migration erstellen (aus src/Mannschaftskasse/ heraus)
dotnet ef migrations add <MigrationName>

# EF Core Datenbank aktualisieren
dotnet ef database update
```

---

## Verzeichnisstruktur

```
mannschaftskasse/
├── data/                     # CSV-Dateien (gitignored)
├── docs/                     # Dokumentation
│   ├── FAHRPLAN.md          # Implementierungs-Roadmap
│   └── PRD.md               # Product Requirements Document
├── src/Mannschaftskasse/    # WPF-Anwendung
│   ├── Models/              # EF Core Entities + Enums
│   ├── Data/                # DbContext + Migrations
│   ├── Services/            # Business-Logik (CSV-Import, Aggregationen)
│   ├── ViewModels/          # MVVM ViewModels
│   ├── Views/               # XAML Views
│   ├── Converters/          # WPF Value Converters
│   └── Resources/           # Styles
├── .gitignore
├── CLAUDE.md                # Diese Datei
├── README.md
└── Mannschaftskasse.sln
```
