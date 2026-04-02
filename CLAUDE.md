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

## Bekannte Fehler und Lösungen

### .NET-Version: .NET 10 (nicht .NET 8)
- **Problem**: Im PRD/FAHRPLAN steht net8.0, installiert ist aber .NET 10.0.201
- **Lösung**: Target-Framework auf `net10.0-windows` anpassen. `dotnet new wpf` akzeptiert nur `--framework net10.0` (ohne -windows), das .csproj korrigiert das automatisch auf `net10.0-windows7.0`
- **Gilt für**: `.csproj`, alle Dokumentation die das Framework nennt

### .slnx statt .sln (Solution-Format)
- **Problem**: `dotnet new sln` erstellt in .NET 10 eine `.slnx`-Datei (neues Format), nicht `.sln`
- **Lösung**: `dotnet sln Mannschaftskasse.slnx add ...` verwenden
- **Gilt für**: Alle `dotnet sln`-Befehle in diesem Projekt

### EF Core Design-Time: IDesignTimeDbContextFactory erforderlich
- **Problem**: `dotnet ef migrations add` schlägt fehl mit "Unable to resolve service for DbContextOptions", wenn der DbContext nur per Constructor Injection konfiguriert ist
- **Lösung**: `AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>` in `Data/` anlegen, die den Context mit hartkodierter Verbindungszeichenfolge erstellt. Diese Factory wird nur von EF Tools verwendet, nicht zur Laufzeit
- **Gilt für**: Jedes Mal, wenn neue Migrations erstellt werden sollen

### dotnet-ef nicht im PATH nach Installation
- **Problem**: `dotnet ef` nicht gefunden, obwohl `dotnet tool install --global dotnet-ef` erfolgreich war
- **Lösung**: Vollständigen Pfad verwenden: `%USERPROFILE%\.dotnet\tools\dotnet-ef.exe migrations add ...`
- **Gilt für**: Alle `dotnet-ef`-Aufrufe in diesem Projekt

### .gitignore: case-insensitive auf Windows (data/ trifft auch Data/)
- **Problem**: `.gitignore`-Eintrag `data/` (Kleinschreibung) trifft auf Windows (case-insensitive Filesystem) auch den Quellcode-Ordner `src/.../Data/`, was dessen Staging verhindert
- **Lösung**: Absolute Root-Referenz verwenden: `/data/` statt `data/` — das Slash-Prefix verankert das Pattern am Repository-Root
- **Gilt für**: Alle gitignore-Einträge die Ordner im Root ausschließen sollen, aber nicht gleichnamige Unterordner

### WPF-Prozess sperrt Executable beim Build (MSB3026/MSB3027)
- **Problem**: `dotnet build` schlägt fehl mit "Die Datei wird durch Mannschaftskasse (XXXXX) gesperrt", wenn noch eine alte App-Instanz läuft
- **Lösung**: Prozess-PID aus dem Fehlertext ablesen und `taskkill /F /PID <pid> /T` ausführen. Danach erst neu bauen. `taskkill /F /IM Mannschaftskasse.exe` funktioniert nicht immer — PID ist zuverlässiger
- **Gilt für**: Jedes Mal, wenn eine WPF-App von `dotnet run` oder direkt gestartet wurde und der Build danach fehlschlägt

### WPF-App direkt aus WSL starten: DB-Pfad und Output unzuverlässig
- **Problem**: `cmd.exe /c "start ..."` aus WSL startet die App mit unbekanntem CWD, die SQLite-DB landet an unerwarteter Stelle. `System.Diagnostics.Debug.WriteLine` ist nicht sichtbar. Testen des Imports über die WPF-App ist sehr umständlich
- **Lösung**: Stattdessen ein eigenständiges Konsolen-Testprojekt unter `tests/` anlegen (net10.0-windows wegen Projekt-Referenz auf WPF-Projekt), das die Service-Klassen direkt instanziiert. Ausgabe geht auf stdout und ist sofort sichtbar
- **Gilt für**: Jede Integration/Smoke-Tests in diesem Projekt. Das Testprojekt unter `tests/Mannschaftskasse.ImportTest` kann wiederverwendet werden

### SQLite auf WSL /mnt/c: disk I/O error bei Python-Zugriff
- **Problem**: Python's `sqlite3` schlägt mit "disk I/O error" fehl, wenn die DB-Datei auf `/mnt/c/` liegt (NTFS via 9p-Mount)
- **Lösung**: DB zuerst nach `/tmp/` kopieren: `cp /mnt/c/.../*.db /tmp/test.db` und dann dort öffnen. Oder DB auf WSL-Dateisystem (z.B. `~/`) ablegen
- **Gilt für**: Alle direkten SQLite-Zugriffe aus Linux/WSL auf Windows-Dateisystempfade

### git commit mit Leerzeichen in Commit-Message (Windows cmd.exe)
- **Problem**: `cmd.exe /c "git commit -m \"Nachricht mit Leerzeichen\""` — cmd.exe trennt die Message an Leerzeichen auf und interpretiert Wörter als weitere Parameter
- **Lösung**: Commit-Message in eine temporäre Datei schreiben und `git commit -F .commitmsg` verwenden, danach die Datei löschen
- **Gilt für**: Alle git-Operationen die aus WSL via cmd.exe ausgeführt werden

### WPF XAML: TextTransform und LetterSpacing existieren nicht
- **Problem**: `<Setter Property="TextTransform" Value="Uppercase" />` und `<Setter Property="LetterSpacing" Value="1" />` sind CSS/Uno-Eigenschaften die in WPF nicht existieren — Build schlägt mit MC4005 fehl
- **Lösung**: Einfach weglassen. Uppercase-Effekt in WPF nur mit Binding-Konverter oder `Typography.Capitals` erreichbar
- **Gilt für**: Alle Style-Properties die aus Web-/CSS-Kontext bekannt sind

### WPF XAML: TextBox.Text kann nicht doppelt gesetzt werden
- **Problem**: Eine TextBox mit `Text="{Binding ...}"` und dann einem inneren `<Style>` der ebenfalls `Text` oder `Background` setzt schlägt mit MC3024 fehl: "Eigenschaft wurde bereits festgelegt"
- **Lösung**: Placeholder-Effekte in WPF über einen separaten `TextBlock` mit `IsHitTestVisible="False"` dahinter realisieren, oder einfach weglassen für den POC
- **Gilt für**: Alle TextBox-Styles mit Placeholder-Emulation in WPF

### CommunityToolkit.Mvvm: RelayCommand mit CanExecute aktualisiert sich nicht automatisch
- **Problem**: `[RelayCommand(CanExecute = nameof(MyBoolProperty))]` aktiviert/deaktiviert den Button NICHT automatisch, wenn sich `MyBoolProperty` ändert — obwohl die Property mit `[ObservableProperty]` deklariert ist. Der Source Generator registriert keine automatische Verbindung zwischen Property-Änderung und `CanExecuteChanged`.
- **Lösung**: Explizit `partial void OnMyBoolPropertyChanged(bool value) => MyCommand.NotifyCanExecuteChanged();` hinzufügen. Außerdem redundante `IsEnabled="{Binding MyBoolProperty}"` Bindings im XAML entfernen — das Command-System verwaltet den Enabled-Status selbst.
- **Gilt für**: Jeden `[RelayCommand]` der eine bool-Property als `CanExecute` verwendet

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
