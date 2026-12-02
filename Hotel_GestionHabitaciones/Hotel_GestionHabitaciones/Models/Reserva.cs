using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_GestionHabitaciones.Models;

// MODELO de la tabla Reservas.
// Aqui ademas de las columnas tenemos las RELACIONES con otras tablas:
//  - 1:N con Habitaciones: una habitacion tiene muchas reservas, una reserva es de una habitacion.
//  - N:M con Clientes: se hace a traves de la tabla intermedia Clientes_Reservas.
[Table("Reservas")]
public class Reserva
{
    [Key]
    [Column("id_reserva")]
    public int IdReserva { get; set; }

    [Column("id_habitacion")]
    public int IdHabitacion { get; set; }            // clave foranea a Habitaciones

    [Column("fecha_entrada")]
    public DateTime FechaEntrada { get; set; } = DateTime.Today;

    [Column("fecha_salida")]
    public DateTime FechaSalida { get; set; } = DateTime.Today.AddDays(1);

    // decimal? (con interrogacion) porque puede ser NULL: el precio lo calcula
    // la aplicacion 2 y hasta entonces la columna esta vacia.
    [Column("precio_total")]
    public decimal? PrecioTotal { get; set; }

    [Column("estado")]
    public string Estado { get; set; } = "Pendiente";

    // ---------- PROPIEDADES DE NAVEGACION ----------
    // No son columnas: son los objetos relacionados. Entity Framework los rellena
    // cuando hacemos .Include(...) al leer (es como un JOIN en SQL).

    // [ForeignKey("IdHabitacion")] le dice que la habitacion se busca con IdHabitacion
    [ForeignKey("IdHabitacion")]
    public Habitacion Habitacion { get; set; }

    // Las filas de la tabla intermedia que tienen esta reserva.
    // [ForeignKey("IdReserva")] hace falta porque si no EF se inventa una columna
    // "ReservaIdReserva" que no existe y falla (nos paso y tardamos en verlo).
    [ForeignKey("IdReserva")]
    public List<ClienteReserva> ClientesReservas { get; set; } = new List<ClienteReserva>();

    // ---------- DATOS SOLO PARA ENSEÑAR EN EL DATAGRID ----------
    // [NotMapped] = no estan en la base de datos, se calculan con lo que ya tenemos.

    [NotMapped]
    public int NumeroHabitacion
    {
        // si la habitacion todavia no esta cargada devolvemos 0 para no tener un null
        get { return Habitacion == null ? 0 : Habitacion.Numero; }
    }

    [NotMapped]
    public int Personas
    {
        // cada fila de la tabla intermedia es un cliente de la reserva
        get { return ClientesReservas.Count; }
    }

    [NotMapped]
    public string Clientes
    {
        get
        {
            // juntamos los nombres separados por coma: "Carlos, Maria"
            string texto = "";
            foreach (ClienteReserva cr in ClientesReservas)
            {
                if (cr.Cliente != null)
                {
                    if (texto != "") texto += ", ";
                    texto += cr.Cliente.Nombre;
                }
            }
            return texto;
        }
    }
}
