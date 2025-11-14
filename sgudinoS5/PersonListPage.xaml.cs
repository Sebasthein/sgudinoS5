using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using sgudinoS5.Clases;
using sgudinoS5.Models;

namespace sgudinoS5;

public partial class PersonListPage : ContentPage
{
    private readonly PersonaRepository _personaRepository;
    private ObservableCollection<Persona> _personas;

    public PersonListPage(PersonaRepository personaRepository)
    {
        InitializeComponent();
        _personaRepository = personaRepository;
        _personas = new ObservableCollection<Persona>();
        listaPersonas.ItemsSource = _personas;

        // Don't load data in constructor - let OnAppearing handle it
    }

    private async void LoadPersonas()
    {
        try
        {
            // Add a small delay to ensure page is fully loaded
            await Task.Delay(100);

            var personas = _personaRepository.GetAllPersons();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                _personas.Clear();
                foreach (var persona in personas)
                {
                    _personas.Add(persona);
                }

                StatusLabel.Text = $"Total de personas: {_personas.Count}";
            });
        }
        catch (Exception ex)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                StatusLabel.Text = $"Error al cargar: {ex.Message}";
            });
        }
    }

    private async void AddPersonButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            var crudPage = new PersonCRUDPage(_personaRepository);
            await Navigation.PushAsync(crudPage);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error al navegar: {ex.Message}", "OK");
        }
    }

    private async void EditButton_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Persona persona)
        {
            try
            {
                var crudPage = new PersonCRUDPage(_personaRepository, persona);
                await Navigation.PushAsync(crudPage);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al navegar: {ex.Message}", "OK");
            }
        }
    }

    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Persona persona)
        {
            bool confirm = await DisplayAlert("Confirmar",
                $"¿Está seguro que desea eliminar a '{persona.Name}'?",
                "Sí, eliminar", "Cancelar");

            if (confirm)
            {
                try
                {
                    _personaRepository.DeletePerson(persona.Id);
                    LoadPersonas();
                    await DisplayAlert("Éxito", "Persona eliminada correctamente", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Error al eliminar: {ex.Message}", "OK");
                }
            }
        }
    }

    private void PersonasCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Limpiar selección para evitar problemas con la UI
        listaPersonas.SelectedItem = null;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Recargar datos cada vez que la página aparece
        LoadPersonas();
    }
}