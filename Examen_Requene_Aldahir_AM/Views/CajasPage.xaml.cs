using Examen_Requene_Aldahir_AM.Models;
using Examen_Requene_Aldahir_AM.Services;

namespace Examen_Requene_Aldahir_AM.Views;

public partial class CajasPage : ContentPage
{
    public CajasPage()
    {
        InitializeComponent();
    }

    // Se recarga cada vez que se vuelve a esta página
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        var cajas = await App.Db.GetCajasAsync();
        foreach (var c in cajas)
        {
            var bonches = await App.Db.GetBonchesAsync(c.Id);
            var validos = bonches.Where(b => !b.Rechazado).ToList();
            c.Resumen = $"{c.TipoCaja} · {validos.Count}/{ReglasNegocio.MaxBonches(c.TipoCaja)} bonches · " +
                        $"{validos.Sum(b => b.Tallos)} tallos · {bonches.Count(b => b.Rechazado)} rechazados";
        }
        ListaCajas.ItemsSource = cajas;
    }

    private async void OnNuevaClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CajaDetallePage(new Caja()));
    }

    private async void OnRechazosClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RechazosPage());
    }

    private async void OnCajaSeleccionada(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Caja caja)
        {
            ListaCajas.SelectedItem = null;
            await Navigation.PushAsync(new CajaDetallePage(caja));
        }
    }
}
