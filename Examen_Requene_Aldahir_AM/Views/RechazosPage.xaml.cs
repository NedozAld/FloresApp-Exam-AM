using Examen_Requene_Aldahir_AM.Models;

namespace Examen_Requene_Aldahir_AM.Views;

public partial class RechazosPage : ContentPage
{
    public RechazosPage()
    {
        InitializeComponent();
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var rechazados = await App.Db.GetRechazadosAsync();
        var cajas = (await App.Db.GetCajasAsync()).ToDictionary(c => c.Id);

        LblTotales.Text = $"{rechazados.Count} bonches rechazados · {rechazados.Sum(b => b.Tallos)} tallos";
        LblPorCausa.Text = Agrupar("Por causa", rechazados, b => b.CausaRechazo ?? "Sin causa");
        LblPorVariedad.Text = Agrupar("Por variedad", rechazados, b => b.VariedadNombre);
        LblPorCosechador.Text = Agrupar("Por cosechador", rechazados, b => b.Cosechador);
        LblPorBloque.Text = Agrupar("Por bloque", rechazados, b => b.Bloque);

        ListaRechazos.ItemsSource = rechazados.Select(b => new RechazoItem
        {
            Titulo = b.Titulo,
            Causa = b.CausaRechazo ?? "",
            Detalle = $"Caja {(cajas.TryGetValue(b.CajaId, out var c) ? c.CodigoEtiqueta : "?")} · " +
                      $"Bloque {b.Bloque} · Cosechó: {b.Cosechador}"
        }).ToList();
    }

    private static string Agrupar(string titulo, List<Bonche> lista, Func<Bonche, string> clave)
    {
        if (lista.Count == 0) return $"{titulo}: -";
        var grupos = lista.GroupBy(clave)
                          .OrderByDescending(g => g.Count())
                          .Select(g => $"{g.Key} ({g.Count()})");
        return $"{titulo}: {string.Join(", ", grupos)}";
    }
}
