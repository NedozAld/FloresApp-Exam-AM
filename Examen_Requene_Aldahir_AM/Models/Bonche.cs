using SQLite;

namespace Examen_Requene_Aldahir_AM.Models;

// Tabla 3: detalle
[Table("Bonche")]
public class Bonche
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int CajaId { get; set; }

    [Indexed]
    public int VariedadId { get; set; }

    public string Bloque { get; set; } = "";

    public string Cosechador { get; set; } = "";

    public int Tallos { get; set; }

    public int LongitudCm { get; set; }

    public bool Rechazado { get; set; }

    public string? CausaRechazo { get; set; }

    // ---- Propiedades solo para mostrar en pantalla (no se guardan) ----
    [Ignore]
    public string VariedadNombre { get; set; } = "";

    [Ignore]
    public string Titulo => $"{VariedadNombre} · {LongitudCm} cm · {Tallos} tallos";

    [Ignore]
    public string Subtitulo => $"Bloque {Bloque} · Cosechó: {Cosechador}";

    [Ignore]
    public string EstadoTexto => Rechazado ? $"RECHAZADO: {CausaRechazo}" : "OK";

    [Ignore]
    public Color EstadoColor => Rechazado ? Colors.Red : Colors.Green;
}
