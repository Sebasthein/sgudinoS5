using System;
using SQLite;

namespace sgudinoS5.Models;

[Table("Personas")]
public class Persona
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Name { get; set; }


}
