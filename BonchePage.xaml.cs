using ExamenAppsMoviles_HernandezAngelo.Data;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo;

public partial class BonchePage : ContentPage
{
    private readonly Cajas cajasDb;
    private readonly Variedades variedadesDb;
    private readonly Bonches bonchesDb;
    private readonly int cajaId;
    private readonly int? boncheId;
    private List<Variedad> listaVariedades = new List<Variedad>();

    public BonchePage(int cajaId, int? boncheId)
    {
        InitializeComponent();
        this.cajaId = cajaId;
        this.boncheId = boncheId;

        variedadesDb = new Variedades("floricola.db");
        cajasDb = new Cajas("floricola.db");
        bonchesDb = new Bonches("floricola.db");

        CargarDatosIniciales();
    }

    private void CargarDatosIniciales()
    {
        Caja? caja = cajasDb.LeerPorId(cajaId);
        if (caja != null)
        {
            CajaInfoLabel.Text = $"Caja: {caja.CodigoEtiqueta} ({caja.TipoCaja}) - {caja.Cliente}";
        }

        listaVariedades = variedadesDb.Leer();
        VariedadPicker.ItemsSource = listaVariedades;

        if (boncheId.HasValue)
        {
            Bonche? bonche = bonchesDb.LeerPorId(boncheId.Value);
            if (bonche != null)
            {
                VariedadPicker.SelectedItem = listaVariedades.FirstOrDefault(v => v.Id == bonche.VariedadId);
                BloqueEntry.Text = bonche.Bloque;
                CosechadorEntry.Text = bonche.Cosechador;
                LongitudEntry.Text = bonche.LongitudCm.ToString();
                TallosEntry.Text = bonche.Tallos.ToString();
                RechazadoSwitch.IsToggled = bonche.Rechazado;
                CausaRechazoEntry.IsEnabled = bonche.Rechazado;
                CausaRechazoEntry.Text = bonche.CausaRechazo;
            }
            cmdEliminar.IsVisible = true;
        }
        else
        {
            cmdEliminar.IsVisible = false;
            if (listaVariedades.Count > 0)
            {
                VariedadPicker.SelectedIndex = 0;
            }
        }
    }

    private void VariedadPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (VariedadPicker.SelectedItem is Variedad variedad)
        {
            RangoVariedadLabel.Text = $"Rango permitido: {variedad.LongitudMinCm} - {variedad.LongitudMaxCm} cm";
        }
        else
        {
            RangoVariedadLabel.Text = string.Empty;
        }
    }

    private void LongitudEntry_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (double.TryParse(LongitudEntry.Text, out double longitud) && longitud > 0)
        {
            TallosEntry.Text = (longitud >= 80 ? 20 : 25).ToString();
        }
        else
        {
            TallosEntry.Text = string.Empty;
        }
    }

    private void RechazadoSwitch_Toggled(object? sender, ToggledEventArgs e)
    {
        CausaRechazoEntry.IsEnabled = e.Value;
        if (!e.Value)
        {
            CausaRechazoEntry.Text = string.Empty;
        }
    }

    private async void cmdGuardar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            Caja? caja = cajasDb.LeerPorId(cajaId);
            if (caja == null)
            {
                await DisplayAlertAsync("Error", "No se encontró la caja", "OK");
                return;
            }

            if (caja.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Caja Cerrada", "Una caja cerrada no puede editarse. Reábrala primero indicando el motivo", "OK");
                return;
            }

            if (VariedadPicker.SelectedItem is not Variedad variedad)
            {
                await DisplayAlertAsync("Validación", "Seleccione una variedad", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(BloqueEntry.Text) || string.IsNullOrWhiteSpace(CosechadorEntry.Text))
            {
                await DisplayAlertAsync("Validación", "Ingrese el bloque y el cosechador", "OK");
                return;
            }

            if (!double.TryParse(LongitudEntry.Text, out double longitud) || longitud <= 0)
            {
                await DisplayAlertAsync("Validación", "Ingrese una longitud válida en centímetros", "OK");
                return;
            }

            if (longitud < variedad.LongitudMinCm || longitud > variedad.LongitudMaxCm)
            {
                await DisplayAlertAsync(
                    "Longitud fuera de rango",
                    $"La variedad {variedad.Nombre} admite longitudes entre {variedad.LongitudMinCm} y {variedad.LongitudMaxCm} cm",
                    "OK");
                return;
            }

            bool rechazado = RechazadoSwitch.IsToggled;
            string causaRechazo = CausaRechazoEntry.Text?.Trim() ?? string.Empty;
            if (rechazado && string.IsNullOrWhiteSpace(causaRechazo))
            {
                await DisplayAlertAsync("Validación", "Ingrese la causa del rechazo", "OK");
                return;
            }

            if (!rechazado)
            {
                int activos = bonchesDb.ContarActivosPorCaja(cajaId, boncheId);
                int maximo = caja.TipoCaja == "QB" ? 4 : 8;
                if (activos >= maximo)
                {
                    await DisplayAlertAsync(
                        "Capacidad máxima alcanzada",
                        $"Una caja tipo {caja.TipoCaja} admite máximo {maximo} bonches aprobados",
                        "OK");
                    return;
                }
            }

            int tallos = longitud >= 80 ? 20 : 25;

            Bonche bonche = new Bonche
            {
                Id = boncheId ?? 0,
                CajaId = cajaId,
                VariedadId = variedad.Id,
                Bloque = BloqueEntry.Text.Trim(),
                Cosechador = CosechadorEntry.Text.Trim(),
                Tallos = tallos,
                LongitudCm = longitud,
                Rechazado = rechazado,
                CausaRechazo = rechazado ? causaRechazo : string.Empty
            };

            if (boncheId.HasValue)
            {
                bonchesDb.Actualizar(bonche);
                await DisplayAlertAsync("Éxito", "Bonche actualizado con éxito", "OK");
            }
            else
            {
                bonchesDb.Insertar(bonche);
                await DisplayAlertAsync("Éxito", "Bonche registrado con éxito", "OK");
            }

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al guardar el bonche: " + ex.Message, "OK");
        }
    }

    private async void cmdEliminar_Clicked(object? sender, EventArgs e)
    {
        try
        {
            if (!boncheId.HasValue)
            {
                return;
            }

            Caja? caja = cajasDb.LeerPorId(cajaId);
            if (caja != null && caja.Estado == "Cerrada")
            {
                await DisplayAlertAsync("Caja Cerrada", "No puede eliminar bonches de una caja cerrada", "OK");
                return;
            }

            bonchesDb.Eliminar(boncheId.Value);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", "Error al eliminar el bonche: " + ex.Message, "OK");
        }
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
