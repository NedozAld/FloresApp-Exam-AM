using Examen_Requene_Aldahir_AM.Models;
using Examen_Requene_Aldahir_AM.Services;

namespace Examen_Requene_Aldahir_AM.Views;

public partial class BonchePage : ContentPage
{
    public static readonly List<string> CausasRechazo = new()
    {
        "Botrytis", "Tallo torcido", "Cabeza pequeña", "Daño mecánico",
        "Plaga (trips/ácaros)", "Pétalos quemados", "Otro"
    };

    private readonly Caja _caja;
    private readonly Bonche _bonche;
    private List<Variedad> _variedades = new();
    private bool _cargado;

    public BonchePage(Caja caja, Bonche bonche)
    {
        InitializeComponent();
        _caja = caja;
        _bonche = bonche;

        PkCausa.ItemsSource = CausasRechazo;
        Title = bonche.Id == 0 ? "Nuevo bonche" : "Editar bonche";
        LblCaja.Text = $"Caja {caja.CodigoEtiqueta} ({caja.TipoCaja}) · {caja.Cliente}";
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_cargado) return;
        _cargado = true;

        _variedades = await App.Db.GetVariedadesAsync();
        PkVariedad.ItemsSource = _variedades;

        if (_bonche.Id != 0) // edición: cargar datos
        {
            PkVariedad.SelectedItem = _variedades.FirstOrDefault(v => v.Id == _bonche.VariedadId);
            TxtBloque.Text = _bonche.Bloque;
            TxtCosechador.Text = _bonche.Cosechador;
            TxtLongitud.Text = _bonche.LongitudCm.ToString();
            SwRechazado.IsToggled = _bonche.Rechazado;
            PkCausa.SelectedItem = _bonche.CausaRechazo;
        }

        BtnEliminar.IsVisible = _bonche.Id != 0 && !_caja.EstaCerrada;

        // Regla 5: caja cerrada = solo lectura
        if (_caja.EstaCerrada)
        {
            PkVariedad.IsEnabled = TxtBloque.IsEnabled = TxtCosechador.IsEnabled =
                TxtLongitud.IsEnabled = SwRechazado.IsEnabled = PkCausa.IsEnabled = false;
            BtnGuardar.IsVisible = false;
            LblCaja.Text += "\nCaja cerrada: solo lectura";
        }

        ActualizarCalculos();
    }

    private Variedad? VariedadSeleccionada => PkVariedad.SelectedItem as Variedad;

    private void OnVariedadCambiada(object sender, EventArgs e) => ActualizarCalculos();
    private void OnLongitudCambiada(object sender, TextChangedEventArgs e) => ActualizarCalculos();
    private void OnRechazadoCambiado(object sender, ToggledEventArgs e) => PanelCausa.IsVisible = e.Value;

    // Muestra el rango permitido y calcula los tallos automáticamente (regla 3)
    private void ActualizarCalculos()
    {
        var v = VariedadSeleccionada;
        LblRango.Text = v is null ? "" : $"Color: {v.Color} · Rango permitido: {v.LongitudMinCm} a {v.LongitudMaxCm} cm";

        if (int.TryParse(TxtLongitud.Text, out int cm))
        {
            LblTallos.Text = $"Tallos por bonche: {ReglasNegocio.TallosPorLongitud(cm)}";
            LblValidacionLongitud.Text = v != null && (cm < v.LongitudMinCm || cm > v.LongitudMaxCm)
                ? "Longitud fuera del rango de la variedad"
                : "";
        }
        else
        {
            LblTallos.Text = "Tallos por bonche: -";
            LblValidacionLongitud.Text = "";
        }
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(TxtLongitud.Text, out int cm))
        {
            await DisplayAlert("Validación", "Ingrese una longitud válida en centímetros.", "OK");
            return;
        }

        var variedad = VariedadSeleccionada;
        var candidato = new Bonche
        {
            Id = _bonche.Id,
            CajaId = _caja.Id,
            VariedadId = variedad?.Id ?? 0,
            Bloque = TxtBloque.Text?.Trim() ?? "",
            Cosechador = TxtCosechador.Text?.Trim() ?? "",
            LongitudCm = cm,
            Tallos = ReglasNegocio.TallosPorLongitud(cm),
            Rechazado = SwRechazado.IsToggled,
            CausaRechazo = SwRechazado.IsToggled ? PkCausa.SelectedItem as string : null
        };

        // Se leen los datos actuales de la BD para validar
        var cajaActual = await App.Db.GetCajaAsync(_caja.Id) ?? _caja;
        var bonchesActuales = await App.Db.GetBonchesAsync(_caja.Id);

        var error = ReglasNegocio.ValidarBonche(cajaActual, candidato, variedad, bonchesActuales);
        if (error != null)
        {
            await DisplayAlert("Validación", error, "OK");
            return;
        }

        await App.Db.SaveBoncheAsync(candidato);
        await Navigation.PopAsync();
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        if (_caja.EstaCerrada) return;
        if (await DisplayAlert("Eliminar", "¿Eliminar este bonche?", "Sí", "No"))
        {
            await App.Db.DeleteBoncheAsync(_bonche);
            await Navigation.PopAsync();
        }
    }
}
