using System.IO;
using System.IO.Pipes;

namespace Hotel_GestionHabitaciones.Servicios
{
    // EMISOR = CLIENTE de la tuberia con nombre (Named Pipe).
    // Esta hecho con la misma estructura que el Emisor del ejemplo de tuberias de clase:
    // un paso por metodo (conectar, enviar, recibir y cerrar).
    //
    // Una tuberia con nombre es un canal de comunicacion entre dos PROCESOS distintos
    // del mismo ordenador. El servidor (Hotel_Procesador) la crea y espera; nosotros
    // nos conectamos a ella por su nombre. Es SINCRONA: cada paso se queda bloqueado
    // hasta que termina.
    public class Emisor
    {
        // Mismo nombre que en el Receptor. Si no coinciden no se encuentran nunca.
        private const string NombreTuberia = "HotelPipe";

        private NamedPipeClientStream _pipeClient;
        private StreamReader _reader;
        private StreamWriter _writer;

        // Metodo que usa el ViewModel: hace los 4 pasos en orden y devuelve la respuesta
        public string EnviarYRecibir(string texto)
        {
            try
            {
                ConectarAlServidor();
                EnviarDatos(texto);
                return RecibirRespuesta();
            }
            finally
            {
                // finally se ejecuta SIEMPRE, haya error o no: asi la tuberia nunca se queda abierta
                CerrarRecursos();
            }
        }

        // PASO 1: conectarnos.
        // "." = este mismo ordenador. PipeDirection.InOut = vamos a escribir y a leer.
        // Connect(3000) espera como mucho 3 segundos; si el servidor no esta abierto
        // lanza TimeoutException (la capturamos en el ViewModel).
        private void ConectarAlServidor()
        {
            _pipeClient = new NamedPipeClientStream(".", NombreTuberia, PipeDirection.InOut);
            _pipeClient.Connect(3000);

            _reader = new StreamReader(_pipeClient);
            _writer = new StreamWriter(_pipeClient);
        }

        // PASO 2: mandar el JSON en UNA linea. WriteLine añade el salto de linea que el
        // servidor usa para saber donde acaba el mensaje (el lee con ReadLine).
        // Flush obliga a enviar ya lo que esta en el buffer; sin el, el texto se podria
        // quedar guardado en memoria y el servidor esperaria para siempre.
        private void EnviarDatos(string texto)
        {
            _writer.WriteLine(texto);
            _writer.Flush();
        }

        // PASO 3: esperar la respuesta. ReadLine bloquea hasta que llega una linea entera.
        private string RecibirRespuesta()
        {
            string respuesta = _reader.ReadLine();

            if (string.IsNullOrEmpty(respuesta))
            {
                throw new InvalidDataException("El procesador no ha devuelto nada.");
            }
            return respuesta;
        }

        // PASO 4: cerrar en orden inverso a como lo abrimos (writer, reader y tuberia).
        // Comprobamos null porque si Connect fallo, el reader y el writer no se llegaron a crear.
        private void CerrarRecursos()
        {
            if (_writer != null) _writer.Dispose();
            if (_reader != null) _reader.Dispose();
            if (_pipeClient != null) _pipeClient.Dispose();
        }
    }
}
