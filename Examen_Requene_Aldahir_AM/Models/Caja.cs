using SQLite;

namespace Examen_Requene_Aldahir_AM.Models;

public static class EstadosCaja
{
    public const string Armando = "Armando";
    public const string Cerrada = "Cerrada";
}

// Tabla 2: maestro
[Table("Caja")]
public class Caja
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Cliente { get; set; } = "";

    // "QB" o "HB"
    public string TipoCaja { get; set; } = "QB";

    public string CodigoEtiqueta { get; set; } = "";

    // "Armando" o "Cerrada"
    public string Estado { get; set; } = EstadosCaja.Armando;

    public DateTime? FechaCierre { get; set; }

    // Se guarda el último motivo de reapertura (obligatorio al reabrir)
    public string? MotivoReapertura { get; set; }

    public DateTime? FechaReapertura { get; set; }

    [Ignore]
    public bool EstaCerrada => Estado == EstadosCaja.Cerrada;

    [Ignore]
    public Color EstadoColor => EstaCerrada ? Colors.DarkGreen : Colors.DarkOrange;

    // Texto calculado para la lista (no se guarda)
    [Ignore]
    public string Resumen { get; set; } = "";
}
