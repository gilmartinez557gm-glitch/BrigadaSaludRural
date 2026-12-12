using Brigada.Mobile.Views;
using Brigada.Mobile.Services;

namespace Brigada.Mobile;

public partial class InicioPage : ContentPage
{
    private readonly SyncService _sync;

    public InicioPage(SyncService sync)
    {
        InitializeComponent();
        _sync = sync;

        PacientesButton.Clicked += OnPacientesClicked;
        RegistrarAtencionButton.Clicked += OnRegistrarAtencionClicked;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            var count = await _sync.ContarPendientesAsync();
            SincronizacionButton.Text = $"SINCRONIZAR · {count} PENDIENTE(S)";
        }
        catch { SincronizacionButton.Text = "SINCRONIZACIÓN"; }
    }

    private async void OnSincronizacionClicked(object? sender, EventArgs e)
    {
        try
        {
            SincronizacionButton.IsEnabled = false;
            var result = await _sync.SincronizarAsync();
            SincronizacionButton.Text = $"SINCRONIZAR · {result.Remaining} PENDIENTE(S)";
            await DisplayAlert(result.Error is null ? "Sincronización completa" : "Sincronización pendiente",
                result.Error ?? $"Se enviaron {result.Sent} atención(es).", "Aceptar");
        }
        catch (Exception ex) { await DisplayAlert("No se pudo sincronizar", ex.Message, "Aceptar"); }
        finally { SincronizacionButton.IsEnabled = true; }
    }

    private async void OnRegistrarAtencionClicked(object sender, EventArgs e)
    {
        try { await Shell.Current.GoToAsync(nameof(AtencionesPage)); }
        catch (Exception ex) { await DisplayAlert("No se pudo abrir atenciones", ex.Message, "Aceptar"); }
    }

    private async void OnPacientesClicked(object sender, EventArgs e)
    {
        try { await Shell.Current.GoToAsync(nameof(PacientesPage)); }
        catch (Exception ex) { await DisplayAlert("No se pudo abrir pacientes", ex.Message, "Aceptar"); }
    }
}
