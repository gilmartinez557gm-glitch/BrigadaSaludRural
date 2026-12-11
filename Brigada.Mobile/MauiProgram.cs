using Brigada.Mobile.Services;
using Brigada.Mobile.Views;
using Microsoft.Extensions.Logging;

namespace Brigada.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://192.168.1.28:7138/")
        });

        builder.Services.AddSingleton<AuthApiService>();
        builder.Services.AddSingleton<PacientesApiService>();
        builder.Services.AddSingleton<MainPage>();
        builder.Services.AddSingleton<InicioPage>();
        builder.Services.AddSingleton<PacientesPage>();
        builder.Services.AddSingleton<RegistrarPacientePage>();
        builder.Services.AddSingleton<AppShell>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
