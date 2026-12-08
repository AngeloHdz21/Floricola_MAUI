using ExamenAppsMoviles_HernandezAngelo.Data;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo;

public partial class CajaDetallePage : ContentPage
{
    private readonly Cajas cajasDb;
    private readonly Bonches bonchesDb;
    private readonly int cajaId;
    private Caja? cajaActual;
    private List<BoncheDetalle> bonchesActuales = new List<BoncheDetalle>();

    public CajaDetallePage(int cajaId)
    {
        InitializeComponent();
        this.cajaId = cajaId;
        cajasDb = new Cajas("floricola.db");
        bonchesDb = new Bonches("floricola.db");
        TipoCajaPicker.ItemsSource = new List<string> { "QB", "HB" };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarDatos();
    }

    private void CargarDatos()
    {
        cajaActual = cajasDb.LeerPorId(cajaId);
        if (cajaActual == null)
        {
            return;
        }

        bonchesActuales = bonchesDb.LeerPorCaja(cajaId);

        ClienteEntry.Text = cajaActual.Cliente;
        TipoCajaPicker.SelectedItem = cajaActual.TipoCaja;
        CodigoEtiquetaEntry.Text = cajaActual.CodigoEtiqueta;

        BonchesCollectionView.ItemsSource = bonchesActuales;

        ActualizarResumenYEstado();
    }

    private void ActualizarResumenYEstado()
    {
        if (cajaActual == null)
        {
            return;
        }

        List<BoncheDetalle> activos = bonchesActuales.Where(b => !b.Rechazado).ToList();
        int rechazados = bonchesActuales.Count(b => b.Rechazado);
        int maximo = cajaActual.TipoCaja == "QB" ? 4 : 8;
        int totalTallos = activos.Sum(b => b.Tallos);
        List<string> variedades = activos
            .Select(b => b.VariedadNombre)
            .Distinct()
            .OrderBy(v => v)
            .ToList();

        EstadoCajaLabel.Text = $"Estado: {cajaActual.Estado}";
        FechaCierreLabel.IsVisible = !string.IsNullOrEmpty(cajaActual.FechaCierre);
        FechaCierreLabel.Text = $"Fecha de cierre: {cajaActual.FechaCierre}";

        MotivoReaperturaLabel.IsVisible = !string.IsNullOrEmpty(cajaActual.MotivoReapertura);
        MotivoReaperturaLabel.Text = $"Último motivo de reapertura: {cajaActual.MotivoReapertura}";

        ResumenBonchesLabel.Text = $"Bonches en caja: {activos.Count} / {maximo} (Rechazados: {rechazados})";
        ResumenTallosLabel.Text = $"Total de tallos: {totalTallos}";
        ResumenVariedadesLabel.Text = variedades.Count > 0
            ? $"Variedades distintas ({variedades.Count}): {string.Join(", ", variedades)}"
            : "Variedades distintas (0): Ninguna";

        bool estaCerrada = cajaActual.Estado == "Cerrada";
        ClienteEntry.IsEnabled = !estaCerrada;
        TipoCajaPicker.IsEnabled = !estaCerrada;
        CodigoEtiquetaEntry.IsEnabled = !estaCerrada;
        cmdGuardarCaja.IsVisible = !estaCerrada;
        cmdCerrarCaja.IsVisible = !estaCerrada;
        cmdEliminarCaja.IsVisible = !estaCerrada;
        cmdAgregarBonche.IsVisible = !estaCerrada;
        cmdReabrirCaja.IsVisible = estaCerrada;
    }

    private async void cmdGuardarCaja_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (cajaActual == null)
            {
                return;
            }

            if (cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Validación", "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ClienteEntry.Text) || string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el cliente y el código de etiqueta", "OK");
                return;
            }

            string nuevoTipo = TipoCajaPicker.SelectedItem?.ToString() ?? "QB";
            int activos = bonchesDb.ContarActivosPorCaja(cajaActual.Id);
            if (nuevoTipo == "QB" && activos > 4)
            {
                await DisplayAlertAsync("Validación", "No puede cambiar a tipo QB porque la caja ya tiene más de 4 bonches aprobados", "OK");
                return;
            }

            cajaActual.Cliente = ClienteEntry.Text.Trim();
            cajaActual.TipoCaja = nuevoTipo;
            cajaActual.CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim();

            cajasDb.Actualizar(cajaActual);
            ActualizarResumenYEstado();
            await DisplayAlertAsync("Éxito", "Caja actualizada con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar la caja: " + ex.Message, "OK");
        }
    }

    private async void cmdCerrarCaja_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (cajaActual == null)
            {
                return;
            }

            int activos = bonchesActuales.Count(b => !b.Rechazado);
            if (bonchesActuales.Count == 0 || activos == 0)
            {
                await DisplayAlertAsync("Validación", "No se permite cerrar una caja vacía ni una caja que contenga únicamente bonches rechazados", "OK");
                return;
            }

            cajaActual.Estado = "Cerrada";
            cajaActual.FechaCierre = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            cajasDb.Actualizar(cajaActual);

            ActualizarResumenYEstado();
            await DisplayAlertAsync("Éxito", "Caja cerrada con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al cerrar la caja: " + ex.Message, "OK");
        }
    }

    private async void cmdReabrirCaja_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (cajaActual == null)
            {
                return;
            }

            string? motivo = await DisplayPromptAsync("Reabrir Caja", "Ingrese obligatoriamente el motivo de reapertura:", "Reabrir", "Cancelar");
            if (motivo == null)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(motivo))
            {
                await DisplayAlertAsync("Validación", "El motivo de reapertura es obligatorio para modificar una caja cerrada", "OK");
                return;
            }

            cajaActual.Estado = "Armando";
            cajaActual.FechaCierre = string.Empty;
            cajaActual.MotivoReapertura = motivo.Trim();
            cajasDb.Actualizar(cajaActual);

            ActualizarResumenYEstado();
            await DisplayAlertAsync("Éxito", "Caja reabierta con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al reabrir la caja: " + ex.Message, "OK");
        }
    }

    private async void cmdEliminarCaja_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (cajaActual == null)
            {
                return;
            }

            if (cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Validación", "No puede eliminar una caja cerrada", "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync("Confirmar", "¿Desea eliminar esta caja y todos sus bonches?", "Sí", "No");
            if (!confirmar)
            {
                return;
            }

            cajasDb.Eliminar(cajaActual.Id);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar la caja: " + ex.Message, "OK");
        }
    }

    private async void BonchesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is BoncheDetalle boncheSeleccionado)
        {
            BonchesCollectionView.SelectedItem = null;

            if (cajaActual != null && cajaActual.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Caja Cerrada", "Una caja cerrada no puede editarse. Reábrala indicando el motivo para modificar sus bonches", "OK");
                return;
            }

            await Navigation.PushAsync(new BonchePage(cajaId, boncheSeleccionado.Id));
        }
    }

    private async void cmdAgregarBonche_Clicked(object? sender, EventArgs e)
    {
        if (cajaActual != null && cajaActual.Estado == "Cerrada")
        {
            await DisplayAlertAsync("Caja Cerrada", "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo", "OK");
            return;
        }

        await Navigation.PushAsync(new BonchePage(cajaId, null));
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
