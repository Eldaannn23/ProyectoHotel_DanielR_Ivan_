using System.ComponentModel.DataAnnotations.Schema;

namespace Hotel_GestionHabitaciones.Models;

// MODELO de la TABLA INTERMEDIA Clientes_Reservas (relacion N:M).
// Un cliente puede estar en muchas reservas y una reserva puede tener varios clientes
// (el titular y sus acompañantes). Como en una base de datos relacional no se puede
// guardar N:M directamente, se crea esta tabla en medio.
//
// Su clave primaria es DOBLE (id_cliente + id_reserva). Eso no se puede poner con [Key]
// en dos propiedades, asi que lo decimos en HotelContext con HasKey(...).
[Table("Clientes_Reservas")]
public class ClienteReserva
{
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Column("id_reserva")]
    public int IdReserva { get; set; }

    // ATRIBUTO PROPIO de la relacion (lo pide el enunciado):
    // true = es el titular de la reserva, false = es un acompañante.
    [Column("es_titular")]
    public bool EsTitular { get; set; }

    // Navegacion al cliente, para poder enseñar su nombre en la tabla de reservas
    [ForeignKey("IdCliente")]
    public Cliente Cliente { get; set; }
}
