using sgudinoS5.Clases;

namespace sgudinoS5;

public partial class MainPage : ContentPage
{
    int count = 0;
    private readonly PersonaRepository _personaRepository;

    public MainPage(PersonaRepository personaRepository)
    {
        InitializeComponent();
        _personaRepository = personaRepository;
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }

    private async void NavigateListBtn_Clicked(object? sender, EventArgs e)
    {
        try
        {
            var listPage = new PersonListPage(_personaRepository);
            await Navigation.PushAsync(listPage);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error al navegar: {ex.Message}", "OK");
        }
    }
}
