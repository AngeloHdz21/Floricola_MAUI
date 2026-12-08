using ExamenAppsMoviles_HernandezAngelo.Data;
using ExamenAppsMoviles_HernandezAngelo.Models;

namespace ExamenAppsMoviles_HernandezAngelo;

public partial class ReporteRechazosPage : ContentPage
{
    private readonly Bonches bonchesDb;

    public ReporteRechazosPage()
    {
        InitializeComponent();
        bonchesDb = new Bonches("floricola.db");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarRechazos();
    }

    private void CargarRechazos()
    {
        List<BoncheDetalle> rechazados = bonchesDb.LeerRechazados();
        RechazosCollectionView.ItemsSource = rechazados;
        TotalRechazadosLabel.Text = $"Total de bonches rechazados: {rechazados.Count}";
        TotalTallosRechazadosLabel.Text = $"Total de tallos rechazados: {rechazados.Sum(b => b.Tallos)}";
    }

    private async void cmdVolver_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
