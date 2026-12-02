using System.IO;
using System.IO.Pipes;

namespace Hotel_Procesador.Servicios
{
    // RECEPTOR = SERVIDOR de la tuberia con nombre. Misma estructura que el Receptor
    // del ejemplo de tuberias de clase: un metodo por paso.
    // Cada objeto Receptor atiende a UNA peticion: espera, lee, contesta y se cierra.
    public class Receptor
    {
        // Tiene que ser el mismo nombre que usa el Emisor de la aplicacion 1
        private const string NombreTuberia = "HotelPipe";

        private NamedPipeServerStream _pipeServer;
        private StreamReader _reader;
        private StreamWriter _writer;

        // PASO 1: crear la tuberia y ESPERAR a que alguien se conecte.
        // WaitForConnection BLOQUEA: el codigo se queda parado en esta linea hasta que la
        // aplicacion 1 hace Connect. Por eso esto se ejecuta en un HILO aparte (ver MainViewModel).
        public void EsperarCliente()
        {
            _pipeServer = new NamedPipeServerStream(NombreTuberia, PipeDirection.InOut);
            _pipeServer.WaitForConnection();

            _reader = new StreamReader(_pipeServer);
            _writer = new StreamWriter(_pipeServer);
        }

        // PASO 2: leer la linea con el JSON. ReadLine espera hasta el salto de linea
        // que manda el Emisor con WriteLine.
        public string LeerDatos()
        {
            return _reader.ReadLine();
        }

        // PASO 3: mandar la respuesta (tambien en una linea).
        // WaitForPipeDrain espera a que el cliente haya leido todo antes de seguir;
        // si cerraramos la tuberia antes, la aplicacion 1 podria quedarse sin respuesta.
        public void EnviarRespuesta(string json)
        {
            _writer.WriteLine(json);
            _writer.Flush();
            _pipeServer.WaitForPipeDrain();
        }

        // PASO 4: cerrar todo en orden inverso para dejar la tuberia libre
        // para la siguiente peticion.
        public void CerrarRecursos()
        {
            if (_writer != null) _writer.Dispose();
            if (_reader != null) _reader.Dispose();
            if (_pipeServer != null) _pipeServer.Dispose();
        }
    }
}
