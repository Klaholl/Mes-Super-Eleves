using Microsoft.AspNetCore.Components.WebView.Wpf;
using Microsoft.Extensions.DependencyInjection;

namespace GestionClasse;

public partial class MainWindow : System.Windows.Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Services : des objets partagés, injectés dans les composants (@inject)
        var services = new ServiceCollection();
        services.AddWpfBlazorWebView();
        services.AddSingleton<Stockage>();
        Vue.Services = services.BuildServiceProvider();

        // Le composant Home s'affiche dans <div id="app">
        Vue.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Home) });
    }
}
