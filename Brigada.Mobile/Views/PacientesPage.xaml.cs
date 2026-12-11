using Brigada.Application.DTOs.Pacientes;
using Brigada.Mobile.Services;

namespace Brigada.Mobile.Views;

public partial class PacientesPage : ContentPage
{
    private readonly PacientesApiService _pacientesService;
    private List<PacienteResponse> _pacientes = new();

    public PacientesPage(PacientesApiService pacientesService)
    {
        InitializeComponent();

        _pacientesService = pacientesService;
        BusquedaPacientes.TextChanged += OnBusquedaTextChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            _pacientes = await _pacientesService.ObtenerTodosAsync();
            MostrarPacientes(_pacientes);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Aceptar");
        }
    }

    private void MostrarPacientes(List<PacienteResponse> pacientes)
    {
        ListaPacientes.ItemsSource = pacientes;
    }

    private void OnBusquedaTextChanged(object sender, TextChangedEventArgs e)
    {
        string busqueda = e.NewTextValue?.Trim() ?? "";

        var resultado = _pacientes
            .Where(p =>
                p.NombreCompleto.Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase) ||
                (p.Dni ?? "").Contains(
                    busqueda, StringComparison.OrdinalIgnoreCase))
            .ToList();

        MostrarPacientes(resultado);
    }

    private async void OnRegistrarPacienteClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegistrarPacientePage));
    }

}
