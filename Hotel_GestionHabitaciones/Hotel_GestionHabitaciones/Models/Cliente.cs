using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_GestionHabitaciones.Models;

// MODELO de la tabla Clientes. Igual que Habitacion: una propiedad por columna.
[Table("Clientes")]
public class Cliente
{
    [Key]
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    // Los inicializamos con "" para que nunca sean null.
    // Asi en las validaciones podemos hacer Dni.Length sin que pete con NullReferenceException.
    [Column("dni")]
    public string Dni { get; set; } = "";

    [Column("nombre")]
    public string Nombre { get; set; } = "";

    [Column("apellidos")]
    public string Apellidos { get; set; } = "";

    [Column("telefono")]
    public string Telefono { get; set; } = "";

    [Column("email")]
    public string Email { get; set; } = "";

    // [NotMapped] = esta propiedad NO existe en la tabla. Si no lo ponemos,
    // Entity Framework buscaria una columna "NombreCompleto" en MySQL y daria error.
    // Solo la usamos para que el ComboBox de reservas enseñe nombre y apellidos juntos.
    [NotMapped]
    public string NombreCompleto { get { return Nombre + " " + Apellidos; } }
}
