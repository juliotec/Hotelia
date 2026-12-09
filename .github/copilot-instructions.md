# Copilot Instructions (local only, never committed: listed in .git/info/exclude)

> **MANDATORY FIRST ACTION ON EVERY USER TURN, ZERO EXCEPTIONS - before any read, command or reply:** create or resume `progreso.md` in the project root (UTF-8 no BOM, CRLF) via a Python script in Temp. STRICTLY FORBIDDEN to start Step N+1 or reply while Step N remains `[ ]`. Mechanics: section 1.

Abbreviations (all our files):
- `Root` = `C:\Ruta\De\Tu\Proyecto` (working repo, WPF C# solution)
- `Temp` = `C:\Ruta\De\Tu\Proyecto\Temp` (disposable scripts and logs, git-excluded)
- `python` = `C:\Julio\Agente\Tools\Python\python.exe` (or your local python.exe path)
- `git` = `C:\Julio\Agente\Tools\PortableGit` (or your local git path)

Never use the editor file tools (`create_file`, `edit_file`, `write_file`, `apply_patch`), the VS read tools (`view`, `view_range`, `get_file`) or the grep tool: every file is created/edited and every read/search goes through a Python script in Temp (no `Get-Content`, `Select-String` or `ReadAllLines`), bounded line ranges only, never whole files (section 3).

## 1. Start here & `progreso.md`
- `progreso.md` is the durable memory (`Goal: ...`, `- [ ] Step N: ...`, exact paths/commands), read and written ONLY via Python in Temp (UTF-8 no BOM, CRLF).
- At turn start, if `progreso.md` exists and matches the task, print it and resume from the first `- [ ]`; otherwise initialize it and start Step 1 immediately without asking (never draft code in thinking or emit plain-text status without a shell/powershell tool call in the same turn).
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

## 3. Terminal, Fast Reading & Fast Python Editing
- **Shell / PowerShell:** Both `shell` and `powershell` tools execute native PowerShell directly—never wrap commands in `cmd /c` and never leave detached background processes.
- **Git hygiene:** Before running `git`, clear VS environment leaks (`Remove-Item Env:GIT_CONFIG_* -ErrorAction Ignore`) and ensure `git` is on `$env:PATH`.
- **No waiting/polling loops** and **no output filtering/redirection** (`Select-Object`, `Out-File`, `Tee-Object`) on build commands so progress is visible live.
- **Token-saving bounded reads:** No read script may print more than **280 lines or 22,000 characters** to the console; process large files inside Python in Temp without dumping them. Before reading line ranges, locate targets first with a Python search script in Temp printing only `path:line | text` matches, then read only `+-20` lines around the match (up to 280 lines only for short files). Decode console/file reads as `utf-8-sig` to tolerate BOMs on Windows.
- **Fast Python file creation & editing (via Temp):**
  1. Never edit file contents directly in the editor or raw PowerShell; PowerShell is only for writing the Temp script and invoking `python`.
  2. When creating a brand-new file (`.cs`, `.xaml`, or Temp script), generate it complete in a single literal PowerShell here-string:
     `[IO.File]::WriteAllText('C:/Ruta/De/Tu/Proyecto/Temp/script.py', @' ... '@)`
     (`'@` alone at column 0 of the closing line so quotes, backslashes, XAML tags, and regexes need zero escaping).
  3. Verify the script size is `> 0` and run it with `python -I -u -X utf8` in the same terminal call:
     `if ((Get-Item path).Length -gt 0) { C:/Julio/Agente/Tools/Python/python.exe -I -u -X utf8 path }`
  4. When modifying an existing file, edit one function, class, or XAML block at a time (never rewrite a whole existing long file blindly). Find each target anchor uniquely, read via `open(p, "rb").read().decode("utf-8-sig").splitlines()`, prepare `data = (...).encode("utf-8")` before `open(..., "wb")`, preserve exact line endings (`\r\n` CRLF for `progreso.md` and `.cs`/`.xaml` on Windows), and print every changed line in full.
  5. Keep every Temp script small and focused on the current step. Never slice or match files by hardcoded line numbers (use unique text anchors); if an approach fails twice on the same problem, stop patching it and switch strategy.
