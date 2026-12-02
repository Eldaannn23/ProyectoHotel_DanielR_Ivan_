using System.Text.Json.Serialization;

namespace Hotel_GestionHabitaciones.Models;

// Lo que RECIBIMOS de la aplicacion 2. Tambien esta copiada igual en Hotel_Procesador.
public class Respuesta
{
    [JsonPropertyName("id_peticion")]
    public string IdPeticion { get; set; }

    // "Correcto", "Error de validación" o "Error técnico"
    [JsonPropertyName("estado")]
    public string Estado { get; set; }

    // Explicacion: el resultado si todo va bien o el campo que falla si no
    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; }

    [JsonPropertyName("noches")]
    public int Noches { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }
}
