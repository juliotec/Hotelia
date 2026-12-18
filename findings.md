# Findings - Auditoria de bugs (Hotelia)

Auditoria completa: se leyo cada linea de los 35 archivos del repo. Un bug por entrada.

## Bugs

### B1. Parseo de fecha de reserva sin cultura fija (dd/mm/aaaa)
- Archivo: `Hotelia\MainWindow.xaml.cs`, linea 577.
- `DateTime.TryParse(fechaReserva.Text, out var fechaEntrada)` usa la cultura de la maquina. El campo se inicializa con `DateTime.Today.ToString("dd/MM/yyyy")` (linea 622) y el mensaje pide `dd/mm/aaaa`. En una maquina con cultura en-US, el valor por defecto (p. ej. `18/12/2026`) no parsea (mes 18 invalido) y la reserva nunca se puede guardar; incluso si parsea, `01/02/2026` se interpreta como enero.
- Correccion: parsear con `DateTime.TryParseExact(fechaReserva.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaEntrada)` (y `using System.Globalization;`).

### B2. Handler vacio ComboReservaHuespedSeleccionado (logica muerta)
- Archivo: `Hotelia\MainWindow.xaml.cs`, lineas 366-368.
- `private void ComboReservaHuespedSeleccionado(ComboHuespedItem item) { }` esta cableado en `MainWindow.xaml` linea 294 (`HuespedSeleccionado="ComboReservaHuespedSeleccionado"`). El equivalente de check-in (`ComboHuespedSeleccionado`, linea 160) llama a `ActualizarTotalCheckIn()`. El formulario de reservas no muestra total, asi que el handler no hace nada: es logica muerta / handler incompleto.
- Correccion: eliminar el handler vacio y el atributo `HuespedSeleccionado` del XAML (o dejar un comentario intencional). Se elimina el cableado sin uso.

### B3. Sangria rota en BtnCancelarHuespedClick
- Archivo: `Hotelia\MainWindow.xaml.cs`, linea 977.
- `private void BtnCancelarHuespedClick(object sender, RoutedEventArgs e)` empieza en columna 1 en vez de con la sangria de 8 espacios del resto de los metodos de la clase.
- Correccion: sangria a 8 espacios.

### B4. Sangria rota en btnNuevoHuesped (XAML)
- Archivo: `Hotelia\MainWindow.xaml`, linea 435.
- `<Button x:Name="btnNuevoHuesped" ...>` empieza en columna 1 en vez de con la sangria de 36 espacios de los botones hermanos (lineas 434 y 436).
- Correccion: sangria a 36 espacios.

### B5. Ruta absoluta hardcodeada en Hotelia.csproj.user
- Archivo: `Hotelia\Hotelia.csproj.user`.
- `PublishProfile` apunta a `C:\Julio\Desarrollo\Hotelia\Hotelia\Properties\PublishProfiles\FolderProfile.pubxml` (ruta absoluta de esta maquina). No es portable.
- Correccion: usar ruta relativa `Properties\PublishProfiles\FolderProfile.pubxml` (o eliminar el archivo .user, que es de maquina y git-excluido).

## Verificados y NO son bugs
- `IsEnabled="{Binding EsLimpieza}"` en "Liberar (Disponible)" (`MainWindow.xaml` 202): el check-out pone la habitacion en Limpieza (linea 516) y `BtnLiberarClick` la pasa a Disponible (linea 312); habilitar el boton solo en Limpieza es el flujo intencional de liberacion.
- `OrderByDescending(e => e.FechaSalidaReal)` en `RefreshHistorial` (linea 1025): `FechaSalidaReal` es `DateTime?`, pero todo registro del historial (`Activa == false`) la tiene asignada en el check-out (linea 514); no hay nulos en la practica.
- Persistencia de la fila de check-in (prompt.txt #4): `RefreshEstancias` (linea 451) filtra `e.Activa`, por lo que la fila permanece visible con su boton de Check-Out tras el check-in. Ya cumple el requisito; sin cambio.
- Doble `PropertyChanged?.Invoke` en `ComboHuespedItem.Display` (lineas 21-22): notifica dos propiedades distintas (`Display` y `ToString`); correcto.
