using ExamenAppsMoviles_HernandezAngelo.Data;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo;

public partial class VariedadesPage : ContentPage
{
    private readonly Variedades variedadesDb;

    public VariedadesPage()
    {
        InitializeComponent();
        variedadesDb = new Variedades("floricola.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarVariedades();
    }

    private void CargarVariedades()
    {
        VariedadesCollectionView.ItemsSource = variedadesDb.Leer();
    }

    private void LimpiarCampos()
    {
        IdEntry.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        ColorEntry.Text = string.Empty;
        MinEntry.Text = string.Empty;
        MaxEntry.Text = string.Empty;
        VariedadesCollectionView.SelectedItem = null;
    }

    private async void cmdCrear_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NombreEntry.Text) || string.IsNullOrWhiteSpace(ColorEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el nombre y color de la variedad", "OK");
                return;
            }

            if (!double.TryParse(MinEntry.Text, out double min) || !double.TryParse(MaxEntry.Text, out double max) || min <= 0 || max < min)
            {
                await DisplayAlertAsync("Validación", "Verifique el rango de longitud mínimo y máximo", "OK");
                return;
            }

            Variedad nueva = variedadesDb.Insertar(new Variedad
            {
                Nombre = NombreEntry.Text.Trim(),
                Color = ColorEntry.Text.Trim(),
                LongitudMinCm = min,
                LongitudMaxCm = max
            });

            IdEntry.Text = nueva.Id.ToString();
            CargarVariedades();
            await DisplayAlertAsync("Éxito", "Variedad registrada con éxito", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al crear variedad: " + ex.Message, "OK");
        }
    }

    private async void cmdActualizar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!int.TryParse(IdEntry.Text, out int id))
            {
                await DisplayAlertAsync("Validación", "Seleccione una variedad de la lista", "OK");
                return;
            }

            if (!double.TryParse(MinEntry.Text, out double min) || !double.TryParse(MaxEntry.Text, out double max) || min <= 0 || max < min)
            {
                await DisplayAlertAsync("Validación", "Verifique el rango de longitud mínimo y máximo", "OK");
                return;
            }

            bool actualizada = variedadesDb.Actualizar(new Variedad
            {
                Id = id,
                Nombre = NombreEntry.Text?.Trim() ?? string.Empty,
                Color = ColorEntry.Text?.Trim() ?? string.Empty,
                LongitudMinCm = min,
                LongitudMaxCm = max
            });

            if (actualizada)
            {
                CargarVariedades();
                await DisplayAlertAsync("Éxito", "Variedad actualizada con éxito", "OK");
            }
            else
            {
                await DisplayAlertAsync("Información", "No se pudo actualizar la variedad", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al actualizar variedad: " + ex.Message, "OK");
        }
    }

    private void cmdLimpiar_Clicked(object? sender, EventArgs e)
    {
        LimpiarCampos();
    }

    private void VariedadesCollectionView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Variedad seleccionada)
        {
            IdEntry.Text = seleccionada.Id.ToString();
            NombreEntry.Text = seleccionada.Nombre;
            ColorEntry.Text = seleccionada.Color;
            MinEntry.Text = seleccionada.LongitudMinCm.ToString();
            MaxEntry.Text = seleccionada.LongitudMaxCm.ToString();
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
