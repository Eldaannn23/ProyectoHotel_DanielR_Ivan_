using System.Text.Json.Serialization;

namespace Hotel_Procesador.Models;

// Lo que nos llega de la aplicacion 1. Es una COPIA exacta de la clase Peticion del
// otro proyecto: tienen que tener los mismos [JsonPropertyName] para que al
// deserializar cada dato vaya a su sitio. Si uno se llamara distinto, ese dato
// se quedaria a 0 o null sin dar ningun error (y costaria encontrarlo).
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
