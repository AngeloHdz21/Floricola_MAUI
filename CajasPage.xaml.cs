using ExamenAppsMoviles_HernandezAngelo.Data;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo;

public partial class CajasPage : ContentPage
{
    private readonly Cajas cajasDb;
    private readonly Variedades variedadesDb;
    private readonly Bonches bonchesDb;

    public CajasPage()
    {
        InitializeComponent();
        variedadesDb = new Variedades("floricola.db");
        cajasDb = new Cajas("floricola.db");
        bonchesDb = new Bonches("floricola.db");

        TipoCajaPicker.ItemsSource = new List<string> { "QB", "HB" };
        TipoCajaPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarCajas();
    }

    private void CargarCajas()
    {
        CajasCollectionView.ItemsSource = cajasDb.Leer();
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ClienteEntry.Text) || string.IsNullOrWhiteSpace(CodigoEtiquetaEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el cliente y el código de etiqueta", "OK");
                return;
            }

            if (TipoCajaPicker.SelectedItem == null)
            {
                await DisplayAlertAsync("Validación", "Seleccione el tipo de caja (QB o HB)", "OK");
                return;
            }

            Caja nueva = cajasDb.Insertar(new Caja
            {
                Cliente = ClienteEntry.Text.Trim(),
                TipoCaja = TipoCajaPicker.SelectedItem.ToString() ?? "QB",
                CodigoEtiqueta = CodigoEtiquetaEntry.Text.Trim(),
                Estado = "Armando",
                FechaCierre = string.Empty,
                MotivoReapertura = string.Empty
            });

            ClienteEntry.Text = string.Empty;
            CodigoEtiquetaEntry.Text = string.Empty;
            TipoCajaPicker.SelectedIndex = 0;

            CargarCajas();
            await Navigation.PushAsync(new CajaDetallePage(nueva.Id));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear la caja: " + ex.Message, "OK");
        }
    }

    private async void cmdBuscar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            string texto = ClienteEntry.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(texto))
            {
                texto = CodigoEtiquetaEntry.Text?.Trim() ?? string.Empty;
            }

            if (string.IsNullOrEmpty(texto))
            {
                CargarCajas();
                return;
            }

            List<Caja> encontradas = cajasDb.Buscar(texto);
            CajasCollectionView.ItemsSource = encontradas;
            if (encontradas.Count == 0)
            {
                await DisplayAlertAsync("Información", "No se encontraron cajas", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al buscar cajas: " + ex.Message, "OK");
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e)
    {
        ClienteEntry.Text = string.Empty;
        CodigoEtiquetaEntry.Text = string.Empty;
        TipoCajaPicker.SelectedIndex = 0;
        CargarCajas();
    }

    private async void CajasCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Caja seleccionada)
        {
            CajasCollectionView.SelectedItem = null;
            await Navigation.PushAsync(new CajaDetallePage(seleccionada.Id));
        }
    }

    private async void cmdReporteRechazos_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReporteRechazosPage());
    }

    private async void cmdVariedades_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new VariedadesPage());
    }
}
