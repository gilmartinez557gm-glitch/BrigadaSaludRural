using System.Globalization;
using Brigada.Application.DTOs.Atenciones;
using Brigada.Application.DTOs.Pacientes;
using Brigada.Mobile.Services;

namespace Brigada.Mobile.Views;

public partial class AtencionesPage : ContentPage
{
    private readonly PacientesApiService _pacientes;
    private readonly AtencionesApiService _atenciones;
    private bool _cargandoPacientes;

    public AtencionesPage(PacientesApiService pacientes, AtencionesApiService atenciones)
    {
        InitializeComponent();
        _pacientes = pacientes;
        _atenciones = atenciones;
        FechaPicker.Date = DateTime.Today;
        ControlPicker.Date = DateTime.Today.AddMonths(1);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            _cargandoPacientes = true;
            PacientePicker.ItemsSource = await _pacientes.ObtenerTodosAsync();
        }
        catch (Exception ex) { await DisplayAlert("No se pudieron cargar los pacientes", ex.Message, "Aceptar"); }
        finally { _cargandoPacientes = false; }
    }

    private async void OnPacienteChanged(object? sender, EventArgs e)
    {
        if (_cargandoPacientes || PacientePicker.SelectedItem is not PacienteResponse paciente) return;
        try { HistorialLista.ItemsSource = await _atenciones.ObtenerAsync(paciente.Id); }
        catch (Exception ex) { await DisplayAlert("No se pudo cargar el historial", ex.Message, "Aceptar"); }
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (PacientePicker.SelectedItem is not PacienteResponse paciente)
        { await DisplayAlert("Falta paciente", "Selecciona un paciente.", "Aceptar"); return; }

        if (!int.TryParse(SistolicaEntry.Text, out var sistolica) ||
            !int.TryParse(DiastolicaEntry.Text, out var diastolica) ||
            !decimal.TryParse(TemperaturaEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var temperatura) ||
            !decimal.TryParse(PesoEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var peso))
        { await DisplayAlert("Datos incompletos", "Ingresa presión, temperatura y peso con valores numéricos.", "Aceptar"); return; }

        var request = new AtencionCreateRequest
        {
            Id = Guid.NewGuid(),
            PacienteId = paciente.Id,
            FechaAtencion = FechaPicker.Date ?? DateTime.Today,
            PresionSistolica = sistolica,
            PresionDiastolica = diastolica,
            TemperaturaC = temperatura,
            PesoKg = peso,
            Motivo = MotivoEntry.Text?.Trim() ?? string.Empty,
            Diagnostico = DiagnosticoEntry.Text?.Trim() ?? string.Empty,
            Tratamiento = TratamientoEntry.Text?.Trim() ?? string.Empty,
            ProximoControl = ControlPicker.Date?.Date == DateTime.Today.AddMonths(1).Date
                ? null : DateOnly.FromDateTime(ControlPicker.Date ?? DateTime.Today)
        };

        try
        {
            var guardada = await _atenciones.CrearAsync(request);
            await DisplayAlert(guardada.TieneAlerta ? "Atención guardada · revisar" : "Atención guardada",
                guardada.TieneAlerta ? "Los signos vitales superan los umbrales configurados. Verifica clínicamente el caso." : "El registro quedó guardado en el servidor.", "Aceptar");
            HistorialLista.ItemsSource = await _atenciones.ObtenerAsync(paciente.Id);
            MotivoEntry.Text = DiagnosticoEntry.Text = TratamientoEntry.Text = string.Empty;
        }
        catch (AtencionGuardadaLocalmenteException ex)
        {
            await DisplayAlert("Pendiente de sincronizar", ex.Message, "Aceptar");
            MotivoEntry.Text = DiagnosticoEntry.Text = TratamientoEntry.Text = string.Empty;
        }
        catch (Exception ex) { await DisplayAlert("No se pudo guardar", ex.Message, "Aceptar"); }
    }
}

