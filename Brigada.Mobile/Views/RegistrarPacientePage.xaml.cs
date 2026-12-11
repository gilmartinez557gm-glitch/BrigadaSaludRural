using Brigada.Application.DTOs.Pacientes;
using Brigada.Mobile.Services;

namespace Brigada.Mobile.Views;

public partial class RegistrarPacientePage : ContentPage
{
    private readonly PacientesApiService _pacientesService;
    private List<ComunidadResponse> _comunidades = new();
    private bool _fechaNacimientoSeleccionada = false;

    public RegistrarPacientePage(PacientesApiService pacientesService)
    {
        InitializeComponent();

        _pacientesService = pacientesService;

        FechaNacimientoPicker.MaximumDate = DateTime.Today;

        FechaNacimientoPicker.DateSelected += (sender, e) =>
        {
            _fechaNacimientoSeleccionada = true;
        };

        CargarComunidades();
    }

    private async void CargarComunidades()
    {
        try
        {
            _comunidades = await _pacientesService.ObtenerComunidadesAsync();
            ComunidadPicker.ItemsSource = _comunidades;
            ComunidadPicker.Title = "Seleccionar comunidad";
        }
        catch (Exception ex)
        {
            await DisplayAlert(
                "Error",
                $"No se pudieron cargar las comunidades: {ex.Message}",
                "Aceptar");
        }
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreEntry.Text))
        {
            await DisplayAlert("Validación", "Ingresa el nombre completo.", "Aceptar");
            return;
        }

        if (!_fechaNacimientoSeleccionada)
        {
            await DisplayAlert(
                "Validación",
                "Selecciona la fecha de nacimiento.",
                "Aceptar");
            return;
        }

        if (SexoPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Validación", "Selecciona el sexo.", "Aceptar");
            return;
        }

        if (ComunidadPicker.SelectedItem is not ComunidadResponse comunidad)
        {
            await DisplayAlert("Validación", "Selecciona una comunidad.", "Aceptar");
            return;
        }

        var request = new PacienteCreateRequest
        {
            NombreCompleto = NombreEntry.Text.Trim(),
            Dni = DniEntry.Text?.Trim(),
            FechaNacimiento = DateOnly.FromDateTime(
                FechaNacimientoPicker.Date ?? DateTime.Today),
            Sexo = SexoPicker.SelectedIndex == 0
                ? Brigada.Domain.Enums.Sexo.Femenino
                : Brigada.Domain.Enums.Sexo.Masculino,
            ComunidadId = comunidad.Id,
            Telefono = TelefonoEntry.Text?.Trim(),
            Alergias = AlergiasEditor.Text?.Trim()
        };

        try
        {
            await _pacientesService.CrearAsync(request);

            await DisplayAlert(
                "Éxito",
                "Paciente registrado correctamente.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
