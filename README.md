# FloresApp – Examen .NET MAUI

**Autor:** Aldahir Requene

Aplicación móvil en .NET MAUI con base de datos SQLite local para registrar el empaque de cajas de rosas de exportación (maestro/detalle).

## Tablas
- **Variedad:** catálogo de variedades de rosas.
- **Caja:** maestro (cliente, tipo QB/HB, código, estado).
- **Bonche:** detalle (variedad, bloque, cosechador, tallos, longitud, rechazo).

## Reglas de negocio
- Caja QB: máximo 4 bonches. Caja HB: máximo 8 (los rechazados no cuentan).
- La longitud del bonche debe estar en el rango de su variedad.
- 25 tallos por bonche; 20 si mide 80 cm o más.
- Resumen en tiempo real: bonches, tallos y variedades.
- Una caja cerrada no se edita; para reabrirla se pide un motivo.
- No se puede cerrar una caja vacía ni con solo bonches rechazados.

## Pantallas
1. Lista de cajas
2. Detalle de la caja
3. Registro y edición de bonche
4. Reporte de rechazos

## Cómo ejecutar
1. Abrir la solución en Visual Studio.
2. Restaurar los paquetes NuGet (`sqlite-net-pcl`, `SQLitePCLRaw.bundle_green`).
3. Seleccionar un emulador Android y presionar ▶.