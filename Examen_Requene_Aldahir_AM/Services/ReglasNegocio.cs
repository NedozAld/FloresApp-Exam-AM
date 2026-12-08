using Examen_Requene_Aldahir_AM.Models;

namespace Examen_Requene_Aldahir_AM.Services;

// Todas las reglas de negocio en un solo lugar
public static class ReglasNegocio
{
    // Regla 1: QB = 4 bonches, HB = 8 bonches
    public static int MaxBonches(string tipoCaja) => tipoCaja == "HB" ? 8 : 4;

    // Regla 3: 25 tallos, salvo 80 cm o más = 20 tallos
    public static int TallosPorLongitud(int longitudCm) => longitudCm >= 80 ? 20 : 25;

    // Los rechazados no cuentan para el límite
    public static int BonchesValidos(IEnumerable<Bonche> bonches) => bonches.Count(b => !b.Rechazado);

    /// <summary>Devuelve un mensaje de error o null si el bonche es válido.</summary>
    public static string? ValidarBonche(Caja caja, Bonche bonche, Variedad? variedad, IEnumerable<Bonche> bonchesDeLaCaja)
    {
        // Regla 5: una caja cerrada no se edita
        if (caja.EstaCerrada)
            return "La caja está cerrada. Debe reabrirla para editarla.";

        if (variedad is null)
            return "Seleccione una variedad.";

        if (string.IsNullOrWhiteSpace(bonche.Bloque))
            return "Ingrese el bloque de donde se cortaron las flores.";

        if (string.IsNullOrWhiteSpace(bonche.Cosechador))
            return "Ingrese la persona que cosechó.";

        // Regla 2: longitud dentro del rango de la variedad
        if (bonche.LongitudCm < variedad.LongitudMinCm || bonche.LongitudCm > variedad.LongitudMaxCm)
            return $"La longitud para {variedad.Nombre} debe estar entre {variedad.LongitudMinCm} y {variedad.LongitudMaxCm} cm.";

        if (bonche.Rechazado && string.IsNullOrWhiteSpace(bonche.CausaRechazo))
            return "Indique la causa del rechazo.";

        // Regla 1: límite de bonches (sin contar rechazados ni el mismo bonche si se está editando)
        if (!bonche.Rechazado)
        {
            int otrosValidos = bonchesDeLaCaja.Count(b => !b.Rechazado && b.Id != bonche.Id);
            int max = MaxBonches(caja.TipoCaja);
            if (otrosValidos >= max)
                return $"Una caja {caja.TipoCaja} admite máximo {max} bonches (los rechazados no cuentan).";
        }

        return null;
    }

    // Regla 6: no cerrar vacía ni solo con rechazados
    public static string? ValidarCierre(IEnumerable<Bonche> bonches)
    {
        var lista = bonches.ToList();
        if (lista.Count == 0)
            return "No se puede cerrar una caja vacía.";
        if (lista.All(b => b.Rechazado))
            return "No se puede cerrar una caja que solo contiene bonches rechazados.";
        return null;
    }

    // Al cambiar el tipo de caja (HB -> QB) no puede quedar sobre el límite
    public static string? ValidarCambioTipo(string nuevoTipo, IEnumerable<Bonche> bonches)
    {
        int validos = BonchesValidos(bonches);
        int max = MaxBonches(nuevoTipo);
        return validos > max
            ? $"La caja tiene {validos} bonches válidos; una caja {nuevoTipo} admite máximo {max}."
            : null;
    }
}
