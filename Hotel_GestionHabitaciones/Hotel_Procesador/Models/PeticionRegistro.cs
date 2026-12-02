namespace Hotel_Procesador.Models;

// Una fila del REGISTRO DE PETICIONES: es lo que se ve en el DataGrid y lo que se
// guarda en el archivo registro_peticiones.json para no perderlo al cerrar.
public class PeticionRegistro
{
    public string IdPeticion { get; set; } = "-";        // "-" si no se pudo leer
    public DateTime FechaHora { get; set; }               // cuando llego
    public string TipoOperacion { get; set; } = "-";

    // ESTADO FINAL: como ha acabado. "Correcto", "Error de validación" o "Error técnico".
    public string EstadoFinal { get; set; }

    // DETALLE: el resultado si fue bien, o el campo concreto que no cumple las reglas.
    public string Detalle { get; set; }

    // ERROR TECNICO: el mensaje de la excepcion, solo si salto una. Lo separamos del
    // estado final porque el enunciado pide distinguir las dos cosas.
    public string ErrorTecnico { get; set; } = "";
}
