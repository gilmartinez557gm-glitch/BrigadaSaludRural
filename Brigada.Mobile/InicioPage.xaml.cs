using Brigada.Mobile.Views;

namespace Brigada.Mobile;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    private async void OnPacientesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(PacientesPage));
    }
}
