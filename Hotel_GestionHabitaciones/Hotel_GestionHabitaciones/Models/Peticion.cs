using System.Text.Json.Serialization;

namespace Hotel_GestionHabitaciones.Models;

// Lo que ENVIAMOS a la aplicacion 2 por la tuberia. No es una tabla de la base de datos.
// Esta clase esta COPIADA igual en el proyecto Hotel_Procesador: si las dos no tienen
// las mismas propiedades, al deserializar el JSON se quedarian datos vacios.
//
// [JsonPropertyName] pone el nombre que tendra cada campo dentro del JSON
// (como en el Datos.cs del ejemplo de tuberias de clase).
public class Peticion
{
    [JsonPropertyName("id_peticion")]
    public string IdPeticion { get; set; }

    [JsonPropertyName("tipo_operacion")]
    public string TipoOperacion { get; set; }

    [JsonPropertyName("fecha_entrada")]
    public DateTime FechaEntrada { get; set; }

    [JsonPropertyName("fecha_salida")]
    public DateTime FechaSalida { get; set; }

    [JsonPropertyName("tipo_habitacion")]
    public string TipoHabitacion { get; set; }

    [JsonPropertyName("precio_noche")]
    public decimal PrecioNoche { get; set; }

    [JsonPropertyName("personas")]
    public int Personas { get; set; }
}
