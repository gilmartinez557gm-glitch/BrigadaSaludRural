using Brigada.Mobile.Views;

namespace Brigada.Mobile;

public partial class AppShell : Shell
{
    public AppShell(MainPage mainPage)
    {
        InitializeComponent();

        MainShellContent.Content = mainPage;

        Routing.RegisterRoute(
            nameof(InicioPage),
            typeof(InicioPage)
        );

        Routing.RegisterRoute(
            nameof(PacientesPage),
            typeof(PacientesPage)
        );

        Routing.RegisterRoute(nameof(AtencionesPage), typeof(AtencionesPage));

        Routing.RegisterRoute(
            nameof(RegistrarPacientePage),
            typeof(RegistrarPacientePage)
        );
    }
}



