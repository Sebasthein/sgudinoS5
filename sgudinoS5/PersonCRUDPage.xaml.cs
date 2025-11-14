using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using sgudinoS5.Clases;
using sgudinoS5.Models;

namespace sgudinoS5;

public partial class PersonCRUDPage : ContentPage
{
    private readonly PersonaRepository _personaRepository;

    public PersonCRUDPage(PersonaRepository personaRepository)
    {
        InitializeComponent();
        _personaRepository = personaRepository;
    }

    public PersonCRUDPage(PersonaRepository personaRepository, Persona personaToEdit)
    {
        InitializeComponent();
        _personaRepository = personaRepository;

        // Pre-fill form for editing
        IdEntry.Text = personaToEdit.Id.ToString();
        NameEntry.Text = personaToEdit.Name;
        StatusLabel.Text = $"Editando persona ID: {personaToEdit.Id}";
        NameEntry.Focus();
    }

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            string nombre = NameEntry.Text?.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                await DisplayAlert("Error", "El nombre es requerido", "OK");
                return;
            }

            if (!string.IsNullOrEmpty(IdEntry.Text) && int.TryParse(IdEntry.Text, out int id))
            {
                // Actualizar persona existente
                var persona = new Persona
                {
                    Id = id,
                    Name = nombre
                };

                _personaRepository.UpdatePerson(persona);
                await DisplayAlert("Éxito", "Persona actualizada correctamente", "OK");
            }
            else
            {
                // Agregar nueva persona
                _personaRepository.AddNewPerson(nombre);
                await DisplayAlert("Éxito", "Persona agregada correctamente", "OK");
            }

            ClearForm();
            // Navigate back to list page
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Error al guardar: {ex.Message}", "OK");
        }
    }

    private void ClearButton_Clicked(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        IdEntry.Text = string.Empty;
        NameEntry.Text = string.Empty;
        StatusLabel.Text = "Listo para agregar nueva persona";
        NameEntry.Focus();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // No need to load data here since this page is now only for CRUD operations
    }
}