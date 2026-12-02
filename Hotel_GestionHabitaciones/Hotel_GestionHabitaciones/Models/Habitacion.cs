using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_GestionHabitaciones.Models;

// MODELO de la tabla Habitaciones.
// Cada objeto Habitacion es una fila de la tabla y cada propiedad es una columna.
// Con los atributos le decimos a Entity Framework como se llama cada cosa en MySQL,
// porque en C# usamos PascalCase (IdHabitacion) y en la base de datos
// las columnas van en minusculas con guion bajo (id_habitacion).
[Table("Habitaciones")]          // nombre de la tabla en MySQL
public class Habitacion
{
    [Key]                         // [Key] = clave primaria (PRIMARY KEY)
    [Column("id_habitacion")]     // nombre real de la columna
    public int IdHabitacion { get; set; }

    [Column("numero")]
    public int Numero { get; set; }

    [Column("tipo")]
    public string Tipo { get; set; }

    [Column("precio")]
    public decimal Precio { get; set; }   // decimal y no double porque es dinero (no pierde decimales)

    [Column("estado")]
    public string Estado { get; set; } = "Disponible";   // valor por defecto al crear una nueva
}
