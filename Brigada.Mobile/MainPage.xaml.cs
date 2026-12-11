using Brigada.Application.DTOs.Auth;
using Brigada.Mobile.Services;

namespace Brigada.Mobile;

public partial class MainPage : ContentPage
{
    private readonly AuthApiService _authApiService;

    public MainPage(AuthApiService authApiService)
    {
        InitializeComponent();

        _authApiService = authApiService;
        LoginButton.Clicked += OnLoginClicked;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        MensajeLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(UsuarioEntry.Text))
        {
            MensajeLabel.Text = "Ingresa tu nombre de usuario.";
            UsuarioEntry.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            MensajeLabel.Text = "Ingresa tu contraseña.";
            PasswordEntry.Focus();
            return;
        }

        LoginButton.IsEnabled = false;
        LoginButton.Text = "Conectando...";

        try
        {
            var request = new LoginRequest
            {
                NombreUsuario = UsuarioEntry.Text.Trim(),
                Password = PasswordEntry.Text
            };

            var resultado = await _authApiService.LoginAsync(request);

            MensajeLabel.Text =
                $"¡Bienvenido, {resultado.NombreCompleto}!";

            await Shell.Current.GoToAsync(nameof(InicioPage));
        }
        catch (HttpRequestException ex)
        {
            MensajeLabel.Text = ex.Message;
        }
        catch (Exception)
        {
            MensajeLabel.Text =
                "No se pudo completar el inicio de sesión. Intenta nuevamente.";
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoginButton.Text = "INICIAR SESIÓN";
        }
    }
}
