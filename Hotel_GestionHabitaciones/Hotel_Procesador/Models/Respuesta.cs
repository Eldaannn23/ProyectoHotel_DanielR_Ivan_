using System.Text.Json.Serialization;

namespace Hotel_Procesador.Models;

// Lo que devolvemos a la aplicacion 1 (copia exacta de la clase del otro proyecto)
public class Respuesta
{
    [JsonPropertyName("id_peticion")]
    public string IdPeticion { get; set; }

    [JsonPropertyName("estado")]
    public string Estado { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; }

    [JsonPropertyName("noches")]
    public int Noches { get; set; }

    [JsonPropertyName("total")]
    public decimal Total { get; set; }
}
