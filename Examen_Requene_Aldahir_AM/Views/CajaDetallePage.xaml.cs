using Examen_Requene_Aldahir_AM.Models;
using Examen_Requene_Aldahir_AM.Services;

namespace Examen_Requene_Aldahir_AM.Views;

public partial class CajaDetallePage : ContentPage
{
    private readonly Caja _caja;
    private List<Bonche> _bonches = new();

    public CajaDetallePage(Caja caja)
    {
        InitializeComponent();
        _caja = caja;

        PkTipo.ItemsSource = new List<string> { "QB", "HB" };
        PkTipo.SelectedItem = caja.TipoCaja;
        TxtCliente.Text = caja.Cliente;
        TxtCodigo.Text = caja.CodigoEtiqueta;

        // Si cambia el tipo, el máximo de bonches se actualiza al instante
        PkTipo.SelectedIndexChanged += (s, e) => ActualizarResumen();
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RecargarAsync();
    }

    private async Task RecargarAsync()
    {
        _bonches = _caja.Id == 0 ? new List<Bonche>() : await App.Db.GetBonchesAsync(_caja.Id);
        ListaBonches.ItemsSource = null;
        ListaBonches.ItemsSource = _bonches;
        ActualizarResumen();
        AplicarEstado();
    }

    // Regla 4: número de bonches, total de tallos y variedades distintas
    private void ActualizarResumen()
    {
        var validos = _bonches.Where(b => !b.Rechazado).ToList();
        string tipo = PkTipo.SelectedItem as string ?? _caja.TipoCaja;

        LblBonches.Text = $"{validos.Count}/{ReglasNegocio.MaxBonches(tipo)}";
        LblTallos.Text = validos.Sum(b => b.Tallos).ToString();

        var variedades = validos.Select(b => b.VariedadNombre).Distinct().OrderBy(n => n).ToList();
        LblNumVariedades.Text = variedades.Count.ToString();
        LblVariedades.Text = variedades.Count == 0
            ? "Sin variedades"
            : "Variedades: " + string.Join(", ", variedades);

        int rechazados = _bonches.Count(b => b.Rechazado);
        LblRechazados.Text = rechazados > 0
            ? $"{rechazados} bonche(s) rechazado(s): no cuentan en el límite ni en el total de tallos"
            : "";
    }

    // Habilita / deshabilita controles según el estado de la caja
    private void AplicarEstado()
    {
        bool cerrada = _caja.EstaCerrada;
        bool nueva = _caja.Id == 0;

        Title = nueva ? "Nueva caja" : $"Caja {_caja.CodigoEtiqueta}";
        LblEstado.Text = cerrada
            ? $"Estado: CERRADA ({_caja.FechaCierre:dd/MM/yyyy HH:mm})"
            : "Estado: ARMANDO";
        LblEstado.TextColor = _caja.EstadoColor;

        TxtCliente.IsEnabled = !cerrada;
        TxtCodigo.IsEnabled = !cerrada;
        PkTipo.IsEnabled = !cerrada;
        BtnGuardar.IsVisible = !cerrada;
        BtnAgregar.IsEnabled = !cerrada;
        BtnCerrar.IsVisible = !cerrada && !nueva;
        BtnReabrir.IsVisible = cerrada;

        LblMotivo.IsVisible = !string.IsNullOrEmpty(_caja.MotivoReapertura);
        LblMotivo.Text = $"Última reapertura ({_caja.FechaReapertura:dd/MM/yyyy HH:mm}): {_caja.MotivoReapertura}";
    }

    private async Task<bool> GuardarCajaAsync()
    {
        if (_caja.EstaCerrada)
        {
            await DisplayAlert("Caja cerrada", "Debe reabrir la caja para modificarla.", "OK");
            return false;
        }

        string cliente = TxtCliente.Text?.Trim() ?? "";
        string codigo = TxtCodigo.Text?.Trim() ?? "";
        string? tipo = PkTipo.SelectedItem as string;

        if (string.IsNullOrEmpty(cliente)) { await DisplayAlert("Validación", "Ingrese el cliente.", "OK"); return false; }
        if (tipo is null) { await DisplayAlert("Validación", "Seleccione el tipo de caja (QB/HB).", "OK"); return false; }
        if (string.IsNullOrEmpty(codigo)) { await DisplayAlert("Validación", "Ingrese el código de etiqueta.", "OK"); return false; }

        if (await App.Db.ExisteCodigoAsync(codigo, _caja.Id))
        {
            await DisplayAlert("Validación", "Ya existe otra caja con ese código de etiqueta.", "OK");
            return false;
        }

        var errorTipo = ReglasNegocio.ValidarCambioTipo(tipo, _bonches);
        if (errorTipo != null) { await DisplayAlert("Validación", errorTipo, "OK"); return false; }

        _caja.Cliente = cliente;
        _caja.CodigoEtiqueta = codigo;
        _caja.TipoCaja = tipo;
        await App.Db.SaveCajaAsync(_caja);
        AplicarEstado();
        return true;
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (await GuardarCajaAsync())
            await DisplayAlert("Listo", "Caja guardada.", "OK");
    }

    private async void OnAgregarBoncheClicked(object sender, EventArgs e)
    {
        // La caja debe existir en la BD antes de agregarle bonches
        if (!await GuardarCajaAsync()) return;
        await Navigation.PushAsync(new BonchePage(_caja, new Bonche { CajaId = _caja.Id }));
    }

    private async void OnBoncheSeleccionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Bonche bonche)
        {
            ListaBonches.SelectedItem = null;
            // Si la caja está cerrada, BonchePage se abre en solo lectura
            await Navigation.PushAsync(new BonchePage(_caja, bonche));
        }
    }

    private async void OnEliminarBoncheSwipe(object sender, EventArgs e)
    {
        if (sender is not SwipeItem item || item.BindingContext is not Bonche bonche) return;

        if (_caja.EstaCerrada)
        {
            await DisplayAlert("Caja cerrada", "Debe reabrir la caja para eliminar bonches.", "OK");
            return;
        }

        if (await DisplayAlert("Eliminar", $"¿Eliminar el bonche {bonche.Titulo}?", "Sí", "No"))
        {
            await App.Db.DeleteBoncheAsync(bonche);
            await RecargarAsync();
        }
    }

    private async void OnCerrarClicked(object sender, EventArgs e)
    {
        if (!await GuardarCajaAsync()) return;

        var error = ReglasNegocio.ValidarCierre(_bonches);
        if (error != null)
        {
            await DisplayAlert("No se puede cerrar", error, "OK");
            return;
        }

        if (!await DisplayAlert("Cerrar caja", "Una caja cerrada ya no se puede editar. ¿Continuar?", "Cerrar", "Cancelar"))
            return;

        _caja.Estado = EstadosCaja.Cerrada;
        _caja.FechaCierre = DateTime.Now;
        await App.Db.SaveCajaAsync(_caja);
        AplicarEstado();
    }

    private async void OnReabrirClicked(object sender, EventArgs e)
    {
        string? motivo = await DisplayPromptAsync("Reabrir caja",
            "Indique el motivo de la reapertura (obligatorio):",
            "Reabrir", "Cancelar", placeholder: "Ej: cambio de pedido del cliente", maxLength: 200);

        if (motivo is null) return; // canceló

        if (string.IsNullOrWhiteSpace(motivo))
        {
            await DisplayAlert("Validación", "El motivo de reapertura es obligatorio.", "OK");
            return;
        }

        _caja.Estado = EstadosCaja.Armando;
        _caja.FechaCierre = null;
        _caja.MotivoReapertura = motivo.Trim();
        _caja.FechaReapertura = DateTime.Now;
        await App.Db.SaveCajaAsync(_caja);
        AplicarEstado();
    }

    private async void OnEliminarCajaClicked(object sender, EventArgs e)
    {
        if (_caja.Id == 0) { await Navigation.PopAsync(); return; }

        if (_caja.EstaCerrada)
        {
            await DisplayAlert("Caja cerrada", "No se puede eliminar una caja cerrada.", "OK");
            return;
        }

        if (await DisplayAlert("Eliminar caja", "Se eliminará la caja y todos sus bonches. ¿Continuar?", "Sí", "No"))
        {
            await App.Db.DeleteCajaAsync(_caja);
            await Navigation.PopAsync();
        }
    }
}
