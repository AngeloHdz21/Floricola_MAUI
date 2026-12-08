using Microsoft.Extensions.DependencyInjection;

namespace ExamenAppsMoviles_HernandezAngelo
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new CajasPage()));
        }
    }
}