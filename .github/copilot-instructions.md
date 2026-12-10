# Copilot Instructions

> **MANDATORY FIRST ACTION ON EVERY USER TURN, ZERO EXCEPTIONS - before any read, command or reply:** create or resume `progreso.md` in the project root (UTF-8 no BOM, CRLF) via a Python script in Temp. STRICTLY FORBIDDEN to start Step N+1 or reply while Step N remains `[ ]`. Mechanics: section 1.

Abbreviations (all our files):
- `Root` = `C:\Julio\Desarrollo\Hotelia` (working repo, WPF C# solution)
- `Temp` = `C:\Julio\Desarrollo\Hotelia\Temp` (disposable scripts and logs, git-excluded)
- `python` = `C:\Julio\Agente\Tools\Python\python.exe` (not on PATH)
- `git` = `C:\Julio\Agente\Tools\PortableGit` (the only git allowed)

Never use the editor file tools (`create_file`, `edit_file`, `write_file`, `apply_patch`), the VS read tools (`view`, `view_range`, `get_file`) or the grep tool: every file is created/edited and every read/search goes through a Python script in Temp (no `Get-Content`, `Select-String` or `ReadAllLines`), bounded line ranges only, never whole files (section 4).

## 1. Start here & `progreso.md`
- `progreso.md` is the durable memory (`Goal: ...`, `- [ ] Step N: ...`, exact paths/commands), read and written ONLY via Python in Temp (UTF-8 no BOM, CRLF).
- At turn start, if `progreso.md` exists and matches the task, print it and resume from the first `- [ ]`; otherwise initialize it and start Step 1 immediately without asking (never draft code in thinking or emit plain-text status without a terminal tool call in the same turn).
- **ATOMIC COMPLETION RULE (NO EXCEPTIONS):** the Temp script that finishes Step N MUST end by replacing `- [ ] Step N:` with `- [x] Step N:` plus ` -> <summary <=10 words>` on that exact line (never in a separate turn/reply); format `- [x] Step 1: Crear modelos Hotel -> Modelos Habitacion y Reserva creados`.
- Never advance with the previous step unchecked; after context pruning, read `progreso.md` first and trust `[x]` lines without re-running them unless a later step fails on them (on error, log it, adjust the remaining `[ ]` steps, max 2 retries; if still failing, stop and keep `progreso.md` on disk).
- Delete `progreso.md` (ONLY that file, never Temp contents) via Python in Temp right before the final response once every step is `[x]`.
- Reply to the user in Spanish.
- Be direct and concise in replies: do not repeat code blocks that did not change.
- When the user asks a question, only answer it: no builds, tests, or edits until the user says to do it; same for any read-only request (status, logs, files): inspect and answer, change nothing.
- Do not ask for confirmation on routine code edits, local git commits, or `dotnet build` checks: execute the task end-to-end and report what was done. Ask only when requirements are ambiguous.

## 2. Project Stack & Rules (WPF + C# + EF Core + SQLite)
- **UI Framework:** WPF (.NET 8/9/10) in C# (Windows). Keep XAML clean and bind UI lists to `ObservableCollection<T>` or standard MVVM / code-behind patterns consistently.
- **Database:** Local SQLite using exclusively the official Microsoft package `Microsoft.EntityFrameworkCore.Sqlite` (no third-party SQLite wrappers).
- **Database Location:** Always resolve the database path dynamically relative to the executable folder (`Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")`) so it stays portable in the same folder as the `.exe`. Initialize schema cleanly on startup (`Database.EnsureCreated()`).
- **Verification:** After creating or modifying `.cs` or `.xaml` files, verify compilation with `dotnet build` directly in PowerShell before marking the build/code step `[x]`. Never launch the GUI `.exe` yourself unless explicitly asked; let the user run and test the window.

## 3. Strict C# Code Style & Folder Architecture (MANDATORY)
1. **Allman Braces Always (No Exceptions):** Every opening brace `{` MUST go on its own new line below the statement, and every closing brace `}` on its own line—even for single-line `if`, `else`, `for`, `foreach`, `while`, `using`, getters/setters, or single-line methods (no K&R same-line `{`, no single-line `if (...) return;`).
2. **Formatting & Blank Lines (Compact, Zero Interleaved Blank Lines):**
   - Always use `var` for local variables when the type is apparent.
   - Separate variable declaration blocks from executable statements with **1 blank line**.
   - **NO blank lines between consecutive statements, `using` directives, XAML attributes/elements, properties, or immediately after `{` / before `}`** (blank lines are ONLY allowed between methods, classes, regions, or between a `var` declaration block and logic—never 2+ consecutive blank lines anywhere).
   - Run `dotnet format whitespace` after editing C# files.
3. **Naming Rules (Strict PascalCase / camelCase & Zero Consecutive Capitals):**
   - **NEVER put two consecutive uppercase letters in any identifier** (classes, methods, properties, fields, parameters, local variables, or XAML `x:Name`). Treat acronyms as normal capitalized words (e.g., use `DbContext`, `Id`, `Ui`, `Sql`, `Pdf`, `BtnCheckInClick` — NEVER `DBContext`, `ID`, `UI`, `SQL`, `PDF`).
   - **Methods & Events:** Strict `PascalCase` with **NO underscores `_`** anywhere in method names (e.g., `NavTableroClick`, `BtnCheckInClick`, `GridHabitacionesSelectionChanged` — NEVER `BtnCheckIn_Click` or `GridHabitaciones_SelectionChanged`; update XAML event attributes to match).
   - **Classes, Structs, Enums, Properties, Constants:** Strict `PascalCase` (no underscores, no consecutive capitals).
   - **Local Variables & Parameters:** Strict `camelCase` (starting with lowercase, no underscores, no consecutive capitals; e.g., `habitacionId`, `totalPagado`).
   - **Private Fields:** `camelCase` or `_camelCase` (no consecutive capitals).
4. **One Class Per File & Clean Folder Structure:**
   - Every class, record, enum, or view-model row/card MUST live in its own dedicated `.cs` file matching the exact class name (`ClassName.cs`). Never put multiple classes inside `MainWindow.xaml.cs` or share a file.
   - Organize the project cleanly into logical folders matching namespaces:
     - `Models/` (EF entities: `Habitacion.cs`, `Huesped.cs`, `Estancia.cs`)
     - `Data/` (`HotelDbContext.cs`)
     - `ViewModels/` or `Dtos/` (UI display models: `HabitacionCard.cs`, `EstanciaRow.cs`, `HabitacionRow.cs`, `HuespedRow.cs`, `HistorialRow.cs`, `ComboHuespedItem.cs`, `ComboHabItem.cs`)
     - `Views/` (if split into UserControls) and root for `App.xaml` / `MainWindow.xaml`.

## 4. Terminal, Fast Reading & Fast Python Editing
- **Terminal execution:** The terminal/shell tool executes native PowerShell directly on Windows—never wrap commands in `cmd /c` and never leave detached background processes.
- **Git hygiene:** Before any command that invokes `git`, clear VS environment leaks (`Remove-Item Env:GIT_CONFIG_* -ErrorAction Ignore`) and prepend PortableGit to PATH: `$env:PATH='C:\Julio\Agente\Tools\PortableGit\cmd;C:\Julio\Agente\Tools\PortableGit\usr\bin;' + $env:PATH`.
- **GitHub Authentication (Local Only):** When pushing commits or tags to GitHub, read the GitHub token dynamically from `C:\Julio\Agente\Keys` inside a Temp Python script or transient PowerShell variable (never print the token to console/logs, never hardcode it in repo files, and always reset remote URLs back to clean HTTPS without credentials after pushing).
- **No waiting/polling loops** and **no output filtering/redirection** (`Select-Object`, `Out-File`, `Tee-Object`) on build commands so progress is visible live.
- **Token-saving bounded reads:** No read script may print more than **280 lines or 22,000 characters** to the console; process large files inside Python in Temp without dumping them. Before reading line ranges, locate targets first with a Python search script in Temp printing only `path:line | text` matches, then read only `+-20` lines around the match (up to 280 lines only for short files). Decode console/file reads as `utf-8-sig` to tolerate BOMs on Windows.
- **Fast Python file creation & editing (via Temp):**
  1. Never edit file contents directly in the editor or raw PowerShell; PowerShell is only for writing the Temp script and invoking `python`. Ensure `Temp` exists (`New-Item -ItemType Directory -Force -Path 'C:\Julio\Desarrollo\Hotelia\Temp' | Out-Null`) before writing scripts.
  2. When creating a brand-new file (`.cs`, `.xaml`, or Temp script), generate it complete in a single literal PowerShell here-string:
     `[IO.File]::WriteAllText('C:\Julio\Desarrollo\Hotelia\Temp\script.py', @' ... '@)`
     (`'@` alone at column 0 of the closing line so quotes, backslashes, XAML tags, and regexes need zero escaping).
  3. Verify the script size is `> 0` and run it with `python -I -u -X utf8` in the same terminal call:
     `if ((Get-Item path).Length -gt 0) { C:\Julio\Agente\Tools\Python\python.exe -I -u -X utf8 path }`
     If missing or 0 bytes, check once more before recreating; no output means it did not run—check the disk before saying it is done.
  4. When modifying an existing file, edit one target block at a time using unique text anchors. Always read with `text = open(p, "rb").read().decode("utf-8-sig").replace("\r\n", "\n")` and write with `open(p, "w", encoding="utf-8", newline="\r\n").write(text)` (NEVER call `.replace("\n", "\r\n")`, which doubles `\r` into blank lines).
  5. Before editing or refactoring any rule, guide, or note file (`.md`), copy the intact original to `C:\Julio\Desarrollo\Hotelia\Temp\bck_<filename>` and transform from that backup in one clean pass. Keep every Temp script small and focused on the current step; never slice or match files by hardcoded line numbers (use unique text anchors).
