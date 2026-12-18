# Reglas Hotelia (WPF C# + EF Core SQLite)

**Primera acción de CADA turno (sin excepciones), antes de leer, comandar o responder:** crear/reanudar `progreso.md` (raíz, UTF-8 sin BOM, CRLF) vía script Python en `Temp`. Prohibido iniciar Paso N+1 o responder con Paso N `[ ]` (mecánica §1).

**Abreviaturas:** `Root`=`C:\Julio\Desarrollo\Hotelia` (repo WPF C#) · `Temp`=`Root\Temp` (descartable, git-excluido) · `python`=`C:\Julio\Agente\Tools\Python\python.exe` (no en PATH) · `git`=`C:\Julio\Agente\Tools\PortableGit` (el único permitido).

**Prohibido:** herramientas de editor (`create_file`, `edit_file`, `write_file`, `apply_patch`), de lectura de VS (`view`, `view_range`, `get_file`), grep, `Get-Content`, `Select-String`, `ReadAllLines`: toda creación/edición/lectura/búsqueda por script Python en `Temp`, solo rangos acotados, nunca archivos completos (§4).

## 1. `progreso.md` (memoria duradera)
- Formato: `Goal: ...` + `- [ ] Paso N: ...` + rutas/comandos exactos. Leer/escribir SOLO vía Python en `Temp` (UTF-8 sin BOM, CRLF).
- Inicio de turno: si existe y coincide con la tarea, imprimirlo y reanudar del primer `[ ]`; si no, inicializarlo y empezar Paso 1 sin preguntar (nunca sólo texto sin llamada a terminal en el mismo turno).
- **Regla atómica:** el script que termina Paso N debe terminar reemplazando `- [ ] Paso N:` por `- [x] Paso N: ... -> resumen <=10 palabras` en esa misma línea (nunca en otro turno). Ej: `- [x] Paso 1: Crear modelos -> Modelos creados`.
- Nunca avanzar con paso anterior sin marcar; tras recorte de contexto, leer `progreso.md` primero y confiar en `[x]` sin re-ejecutar (salvo que un paso posterior falle por ellos: registrar error, ajustar pasos restantes, máx 2 reintentos; si sigue fallando, parar y dejar `progreso.md` en disco).
- Borrar `progreso.md` (solo ese archivo, nunca `Temp`) vía Python en `Temp` justo antes de la respuesta final, con todo `[x]`.
- Responder en español. Directo y conciso: no repetir bloques de código sin cambios.
- Pregunta del usuario: solo responder; sin builds/tests/edits hasta que pida; igual con peticiones de solo lectura (estado, logs, archivos): inspeccionar y responder, no cambiar nada.
- No pedir confirmación para ediciones rutinarias, commits locales ni `dotnet build`: ejecutar de extremo a extremo y reportar. Preguntar solo si los requisitos son ambiguos.

## 2. Stack y reglas de proyecto
- **UI:** WPF (.NET 8/9/10) en C# (Windows). XAML limpio; listas UI ligadas a `ObservableCollection<T>`; MVVM o code-behind consistente.
- **BD:** SQLite local SOLO con `Microsoft.EntityFrameworkCore.Sqlite` (sin envolturas de terceros).
- **Ruta BD:** siempre relativa al directorio del `.exe`: `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")` (portable junto al `.exe`); esquema en arranque con `Database.EnsureCreated()`.
- **Verificación:** tras crear/modificar `.cs` o `.xaml`, compilar con `dotnet build` en PowerShell antes de marcar el paso `[x]`. Nunca lanzar el `.exe` de la GUI salvo petición explícita: la ventana la prueba el usuario.

## 3. Estilo C# y arquitectura (obligatorio)
1. `{` y `}` siempre en línea propia, nunca en la misma que el código.
2. Siempre `var`; declaraciones `var` consecutivas sin línea en blanco entre ellas; un bloque `var` va separado 1 línea en blanco de sentencias no-`var` arriba (salvo justo tras `{`) y abajo.
3. **Nomenclatura:** nunca dos mayúsculas consecutivas en identificadores; métodos/eventos/clases/structs/enums/propiedades/constantes en `PascalCase` sin `_`; variables locales, parámetros y campos privados en `camelCase` (`_camelCase` para campos privados).
4. **Una clase por archivo:** cada clase, record, enum o fila/tarjeta de view-model en su propio `.cs` con el nombre exacto de la clase (`ClassName.cs`). Carpetas: `Models/`, `Data/`, `ViewModels/`, `Views/`; `App.xaml`/`MainWindow.xaml` en la raíz.

## 4. Terminal, lectura y edición rápida (Python en `Temp`)
- **Terminal:** PowerShell 5.1 nativo directo; nunca envolver en `cmd /c`, nunca encadenar con `&&` o `||` (usar `;` o Python), nunca pasar mensajes multilínea o con comillas anidadas a `git commit -m` (usar `git commit -F <archivo_Temp>` o `subprocess.run`), y nunca dejar procesos en segundo plano desligados.
- **Git:** antes de usar `git`: `Remove-Item Env:GIT_CONFIG_* -ErrorAction Ignore` y `$env:PATH='C:\Julio\Agente\Tools\PortableGit\cmd;C:\Julio\Agente\Tools\PortableGit\usr\bin;' + $env:PATH`.
- **GitHub (solo local):** el token se lee dinámicamente de `C:\Julio\Agente\Keys` dentro del script Python de `Temp` o variable de PowerShell transitoria; cada push pasa `-c credential.helper= -c http.https://github.com/.extraheader="AUTHORIZATION: basic <base64(x-access-token:TOKEN)>"` con `GCM_INTERACTIVE=never` y `GIT_TERMINAL_PROMPT=0` (nunca `git push` sin estas flags, para evitar ventanas emergentes de credenciales); nunca imprimir el token ni hardcodearlo en el repo; tras el push, dejar las URLs remote limpias en HTTPS sin credenciales.
- **Builds:** sin bucles de espera/polling ni filtrado/redirección de salida (`Select-Object`, `Out-File`, `Tee-Object`); progreso visible en vivo.
- **Lecturas acotadas:** ningún script de lectura imprime más de **280 líneas o 22.000 caracteres**; procesar archivos grandes dentro de Python sin volcarlos; localizar primero con script de búsqueda que imprime solo `ruta:linea | texto` y leer solo ±20 líneas alrededor (máx 280, solo archivos cortos); decodificar siempre `utf-8-sig`.
- **Creación/edición de archivos:**
  1. Nunca editar directamente con el editor ni PowerShell crudo; PowerShell solo para escribir el script de `Temp` y llamar a `python`. Asegurar `Temp` antes: `New-Item -ItemType Directory -Force -Path 'C:\Julio\Desarrollo\Hotelia\Temp' | Out-Null`.
  2. Archivos nuevos (`.cs`, `.xaml`, script de `Temp`): generarlos completos en un solo here-string literal: `[IO.File]::WriteAllText('...\Temp\script.py', @' ... '@)` (el `'@` de cierre en columna 0: comillas, barras, XAML y regex sin escapar).
  3. Verificar tamaño `> 0` y ejecutar en la misma llamada: `if ((Get-Item ruta).Length -gt 0) { C:\Julio\Agente\Tools\Python\python.exe -I -u -X utf8 ruta }`. Si falta o son 0 bytes, comprobar una vez antes de recrear; sin salida = no se ejecutó: verificar el disco antes de decir que está hecho.
  4. Archivos existentes: un bloque objetivo por edición, con anclas de texto únicas. Leer con `lines = open(p, "rb").read().decode("utf-8-sig").splitlines()` (nunca `.replace("\r\n", "\n").split("\n")`, que deja `\r` huérfanos) y preparar `data = ("\r\n".join(lines) + "\r\n").encode("utf-8")` antes de `open(..., "wb")` (nunca abrir en `"wb"` hasta tener los bytes listos).
  5. Antes de editar/refactorizar un `.md` de reglas/guias/notas, copiar el original intacto a `Temp\bck_<nombre>` y transformar desde ese backup en una sola pasada limpia. Scripts de `Temp` pequeños y enfocados en el paso actual; nunca recortar/corresponder por números de línea hardcodeados (usar anclas de texto únicas).
