using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using Hotel_Procesador.Models;
using Hotel_Procesador.Servicios;

namespace Hotel_Procesador.ViewModels
{
    // VIEWMODEL del procesador. Aqui se juntan las dos partes del enunciado:
    //  PARTE 1: recibir peticiones por la tuberia, procesarlas y contestar.
    //  PARTE 2: HILO + DISPATCHER, para que la ventana no se congele mientras espera.
    // Ademas carga y guarda el registro de peticiones en un archivo JSON.
    public class MainViewModel : ViewModelBase
    {
        // Se crea al lado del .exe (bin\Debug\net10.0-windows)
        private const string ArchivoRegistro = "registro_peticiones.json";

        // Historial de peticiones que enseña el DataGrid
        public ObservableCollection<PeticionRegistro> Registro { get; set; } = new ObservableCollection<PeticionRegistro>();

        // Fila seleccionada: sus datos se ven en el recuadro de detalle
        private PeticionRegistro _seleccionada;
        public PeticionRegistro Seleccionada
        {
            get { return _seleccionada; }
            set { _seleccionada = value; OnPropertyChanged(nameof(Seleccionada)); }
        }

        // Texto de la barra de abajo: "Esperando peticiones...", "Procesando..."
        private string _estadoServidor = "Arrancando...";
        public string EstadoServidor
        {
            get { return _estadoServidor; }
            set { _estadoServidor = value; OnPropertyChanged(nameof(EstadoServidor)); }
        }

        public MainViewModel()
        {
            // 1. Al abrir la aplicacion cargamos las peticiones de veces anteriores
            CargarRegistro();

            // 2. Creamos el HILO que va a escuchar la tuberia.
            //    Si llamaramos a Escuchar() directamente, el hilo principal (el de la ventana)
            //    se quedaria parado en WaitForConnection y la ventana no responderia nunca.
            //    Con un Thread aparte, ese hilo se bloquea y la ventana sigue funcionando.
            Thread hilo = new Thread(Escuchar);

            // IsBackground = true: hilo de SEGUNDO PLANO. Al cerrar la ventana se termina solo.
            // Si fuera de primer plano, el programa seguiria vivo en el Administrador de
            // tareas esperando una conexion aunque hubieramos cerrado la ventana.
            hilo.IsBackground = true;
            hilo.Name = "HiloTuberia";
            hilo.Start();
        }

        // ---------------------------------------------------------------------
        //  ESTE METODO SE EJECUTA EN EL HILO SECUNDARIO
        // ---------------------------------------------------------------------
        private void Escuchar()
        {
            // Bucle infinito: atiende una peticion, cierra y vuelve a esperar la siguiente
            while (true)
            {
                Receptor receptor = new Receptor();

                try
                {
                    CambiarEstado("Esperando peticiones...");
                    receptor.EsperarCliente();            // se queda aqui parado hasta que conectan

                    CambiarEstado("Procesando una petición...");
                    string jsonRecibido = receptor.LeerDatos();

                    PeticionRegistro fila = new PeticionRegistro();
                    fila.FechaHora = DateTime.Now;

                    Respuesta respuesta;
                    try
                    {
                        // DESERIALIZAR: texto JSON -> objeto Peticion.
                        // Si lo que llega no es un JSON valido, Deserialize lanza una
                        // JsonException y saltamos al catch de abajo.
                        Peticion peticion = JsonSerializer.Deserialize<Peticion>(jsonRecibido);
                        fila.IdPeticion = peticion.IdPeticion;
                        fila.TipoOperacion = peticion.TipoOperacion;

                        // VALIDAR y CALCULAR
                        respuesta = Procesador.Procesar(peticion);
                    }
                    catch (Exception ex)
                    {
                        // ERROR TECNICO: el problema no son los datos del hotel, es que
                        // no hemos podido ni leer la peticion. Guardamos el mensaje de la excepcion.
                        respuesta = new Respuesta();
                        respuesta.IdPeticion = "-";
                        respuesta.Estado = "Error técnico";
                        respuesta.Mensaje = "No se ha podido leer la petición";
                        fila.ErrorTecnico = ex.Message;
                    }

                    fila.EstadoFinal = respuesta.Estado;
                    fila.Detalle = respuesta.Mensaje;

                    // SERIALIZAR la respuesta y mandarla a la aplicacion 1
                    receptor.EnviarRespuesta(JsonSerializer.Serialize(respuesta));

                    // DISPATCHER: en WPF solo el hilo que creo la ventana puede tocar
                    // lo que esta enlazado a ella. Si hicieramos Registro.Add(fila) desde
                    // este hilo saltaria una excepcion ("el subproceso que llama no puede
                    // obtener acceso a este objeto..."). Dispatcher.Invoke coge este trozo
                    // de codigo y lo ejecuta en el hilo principal.
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Registro.Add(fila);
                        Seleccionada = fila;
                        GuardarRegistro();
                    });
                }
                catch (Exception)
                {
                    // Si falla la conexion (por ejemplo el cliente se cierra a medias)
                    // no queremos que se caiga el hilo: esperamos un poco y seguimos escuchando.
                    Thread.Sleep(500);
                }
                finally
                {
                    receptor.CerrarRecursos();
                }
            }
        }

        // Cambia el texto de estado desde el hilo secundario (tambien con Dispatcher)
        private void CambiarEstado(string texto)
        {
            Application.Current.Dispatcher.Invoke(() => EstadoServidor = texto);
        }

        // ---------------------------------------------------------------------
        //  ARCHIVO JSON DEL REGISTRO
        // ---------------------------------------------------------------------

        private void CargarRegistro()
        {
            if (!File.Exists(ArchivoRegistro)) return;   // la primera vez todavia no existe

            try
            {
                string json = File.ReadAllText(ArchivoRegistro);
                // DESERIALIZAR: texto -> lista de filas
                List<PeticionRegistro> lista = JsonSerializer.Deserialize<List<PeticionRegistro>>(json);
                foreach (PeticionRegistro p in lista)
                {
                    Registro.Add(p);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido leer el registro de peticiones: " + ex.Message);
            }
        }

        private void GuardarRegistro()
        {
            // WriteIndented = con saltos de linea y sangria, para que el archivo se pueda leer
            JsonSerializerOptions opciones = new JsonSerializerOptions();
            opciones.WriteIndented = true;

            // SERIALIZAR: lista -> texto, y sobrescribimos el archivo entero
            string json = JsonSerializer.Serialize(Registro, opciones);
            File.WriteAllText(ArchivoRegistro, json);
        }
    }
}
