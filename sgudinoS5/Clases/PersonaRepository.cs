using System;
using sgudinoS5.Models;
using SQLite;

namespace sgudinoS5.Clases;

public class PersonaRepository
{
    string ruta;
    SQLiteConnection conn;
    public string mensaje { get; set; }

    public void init()
    {
        if (conn == null)
        {
            conn = new SQLiteConnection(ruta);
            conn.CreateTable<Persona>();
            mensaje = $"Database initialized at: {ruta}";
        }
    }

    public PersonaRepository(string path)
    {
        ruta = path;
    }

    public void AddNewPerson(string nombre)
    {
        try
        {
            init();
            if (string.IsNullOrEmpty(nombre))
                throw new Exception("Nombre requerido");
            Persona persona = new() { Name = nombre };
            conn.Insert(persona);
            mensaje = "Dato ingresado";
        }
        catch (Exception ex)
        {
            mensaje = $"Error: {ex.Message}";
            throw;
        }
    }

    public List<Persona> GetAllPersons()
    {
        try
        {
            init();
            return conn.Table<Persona>().ToList();
        }
        catch (Exception ex)
        {
            mensaje = $"Error: {ex.Message}";
            throw;
        }
    }

    public Persona? GetPersonById(int id)
    {
        try
        {
            init();
            return conn.Table<Persona>().Where(p => p.Id == id).FirstOrDefault();
        }
        catch (Exception ex)
        {
            mensaje = $"Error: {ex.Message}";
            return null;
        }
    }

    public void UpdatePerson(Persona persona)
    {
        try
        {
            init();
            if (persona == null)
                throw new Exception("Persona no puede ser null");
            if (string.IsNullOrEmpty(persona.Name))
                throw new Exception("Nombre requerido");
            
            conn.Update(persona);
            mensaje = "Persona actualizada";
        }
        catch (Exception ex)
        {
            mensaje = $"Error: {ex.Message}";
            throw;
        }
    }

    public void DeletePerson(int id)
    {
        try
        {
            init();
            Persona? persona = conn.Table<Persona>().Where(p => p.Id == id).FirstOrDefault();
            if (persona == null)
                throw new Exception("Persona no encontrada");
            
            conn.Delete(persona);
            mensaje = "Persona eliminada";
        }
        catch (Exception ex)
        {
            mensaje = $"Error: {ex.Message}";
            throw;
        }
    }



}
