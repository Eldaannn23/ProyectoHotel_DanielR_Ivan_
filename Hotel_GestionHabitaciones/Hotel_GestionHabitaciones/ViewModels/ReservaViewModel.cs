using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Hotel_GestionHabitaciones.Data;
using Hotel_GestionHabitaciones.Models;
using Hotel_GestionHabitaciones.Servicios;

namespace Hotel_GestionHabitaciones.ViewModels
{
    // VIEWMODEL de la ventana de Reservas (ReservaView).
    // Es el mas completo porque:
    //  1. Usa las dos claves foraneas (habitacion y clientes).
    //  2. Escribe en la tabla intermedia Clientes_Reservas.
    //  3. Se comunica con la aplicacion 2 por la tuberia para calcular el precio.
    public class ReservaViewModel : ViewModelBase
    {
        private readonly GenericRepository<Reserva> _repoReservas = new GenericRepository<Reserva>();
        private readonly GenericRepository<ClienteReserva> _repoClientesReservas = new GenericRepository<ClienteReserva>();
        private readonly GenericRepository<Habitacion> _repoHabitaciones = new GenericRepository<Habitacion>();
        private readonly GenericRepository<Cliente> _repoClientes = new GenericRepository<Cliente>();

        private ObservableCollection<Reserva> _reservas;
        public ObservableCollection<Reserva> Reservas
        {
            get { return _reservas; }
            set { _reservas = value; OnPropertyChanged(nameof(Reservas)); }
        }

        // Listas para los ComboBox de las claves foraneas
        public List<Habitacion> Habitaciones { get; set; }
        public List<Cliente> Clientes { get; set; }
        public List<string> Estados { get; } = new List<string> { "Pendiente", "Confirmada", "En curso", "Finalizada" };

        private Reserva _reservaSeleccionada;
        public Reserva ReservaSeleccionada
        {
            get { return _reservaSeleccionada; }
            set { _reservaSeleccionada = value; OnPropertyChanged(nameof(ReservaSeleccionada)); }
        }

        // Cliente elegido en el ComboBox de abajo y si es titular (CheckBox).
        // Son los datos que se guardan en la tabla intermedia.
        private int _idClienteElegido;
        public int IdClienteElegido
        {
            get { return _idClienteElegido; }
            set { _idClienteElegido = value; OnPropertyChanged(nameof(IdClienteElegido)); }
        }

        private bool _esTitular = true;
        public bool EsTitular
        {
            get { return _esTitular; }
            set { _esTitular = value; OnPropertyChanged(nameof(EsTitular)); }
        }

        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand AnadirClienteCommand { get; }
        public ICommand CalcularPrecioCommand { get; }
        public ICommand PruebaErrorCommand { get; }

        public ReservaViewModel()
        {
            NuevoCommand = new RelayCommand(_ => Nuevo());
            GuardarCommand = new RelayCommand(_ => Guardar(), _ => ReservaSeleccionada != null);
            EliminarCommand = new RelayCommand(_ => Eliminar(), _ => HaySeleccionGuardada());
            AnadirClienteCommand = new RelayCommand(_ => AnadirCliente(), _ => HaySeleccionGuardada());
            CalcularPrecioCommand = new RelayCommand(_ => CalcularPrecio(), _ => HaySeleccionGuardada());
            PruebaErrorCommand = new RelayCommand(_ => PruebaError());

            Cargar();
            Nuevo();
        }

        // true si hay una reserva elegida en la tabla que ya existe en la base de datos
        private bool HaySeleccionGuardada()
        {
            return ReservaSeleccionada != null && ReservaSeleccionada.IdReserva != 0;
        }

        // CARGAR. Las reservas no las leemos con el repositorio porque necesitamos
        // tambien su habitacion y sus clientes. Include(...) le dice a EF que traiga
        // esas tablas relacionadas (por debajo hace un JOIN). ThenInclude baja un nivel
        // mas: de la tabla intermedia al cliente.
        private void Cargar()
        {
            try
            {
                Habitaciones = _repoHabitaciones.GetAll().OrderBy(h => h.Numero).ToList();
                Clientes = _repoClientes.GetAll().OrderBy(c => c.Nombre).ToList();
                OnPropertyChanged(nameof(Habitaciones));
                OnPropertyChanged(nameof(Clientes));

                using (HotelContext context = new HotelContext())
                {
                    List<Reserva> lista = context.Reservas
                        .Include(r => r.Habitacion)
                        .Include(r => r.ClientesReservas).ThenInclude(cr => cr.Cliente)
                        .OrderBy(r => r.FechaEntrada)
                        .ToList();
                    Reservas = new ObservableCollection<Reserva>(lista);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido conectar con la base de datos:\n" + ex.Message);
                Reservas = new ObservableCollection<Reserva>();
            }
        }

        private void Nuevo()
        {
            ReservaSeleccionada = new Reserva();
            IdClienteElegido = 0;
            EsTitular = true;
        }

        private bool Validar()
        {
            Reserva r = ReservaSeleccionada;

            if (r.IdHabitacion == 0)
            {
                MessageBox.Show("Elige una habitación");
                return false;
            }
            if (r.FechaSalida <= r.FechaEntrada)
            {
                MessageBox.Show("La fecha de salida tiene que ser posterior a la de entrada");
                return false;
            }
            // Al crear una reserva nueva tiene que tener por lo menos un cliente (el titular)
            if (r.IdReserva == 0 && IdClienteElegido == 0)
            {
                MessageBox.Show("Elige el cliente de la reserva");
                return false;
            }
            return true;
        }

        // Hacemos una copia "limpia" de la reserva, SOLO con sus columnas y sin la
        // habitacion ni la lista de clientes. Si le pasamos a EF la reserva con esos
        // objetos dentro, al hacer Update intenta guardarlos tambien y, si hemos
        // cambiado la habitacion en el ComboBox, EF hace caso al objeto viejo y no al id nuevo.
        private Reserva CopiaSinRelaciones(Reserva r)
        {
            Reserva copia = new Reserva();
            copia.IdReserva = r.IdReserva;
            copia.IdHabitacion = r.IdHabitacion;
            copia.FechaEntrada = r.FechaEntrada;
            copia.FechaSalida = r.FechaSalida;
            copia.PrecioTotal = r.PrecioTotal;
            copia.Estado = r.Estado;
            return copia;
        }

        private void Guardar()
        {
            if (!Validar()) return;

            try
            {
                Reserva datos = CopiaSinRelaciones(ReservaSeleccionada);

                if (datos.IdReserva == 0)
                {
                    // 1. INSERT de la reserva. Despues de Add, EF ya le ha puesto el IdReserva
                    //    autoincremental que le ha dado MySQL.
                    _repoReservas.Add(datos);

                    // 2. INSERT en la tabla intermedia uniendo la reserva con el cliente
                    ClienteReserva cr = new ClienteReserva();
                    cr.IdCliente = IdClienteElegido;
                    cr.IdReserva = datos.IdReserva;
                    cr.EsTitular = EsTitular;
                    _repoClientesReservas.Add(cr);
                }
                else
                {
                    // Si cambian las fechas o la habitacion el precio anterior ya no vale
                    datos.PrecioTotal = null;
                    _repoReservas.Update(datos);
                }

                Cargar();
                Nuevo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // Añadir un acompañante a la reserva que esta seleccionada
        private void AnadirCliente()
        {
            if (IdClienteElegido == 0)
            {
                MessageBox.Show("Elige el cliente que quieres añadir");
                return;
            }

            // Un mismo cliente no puede estar dos veces en la misma reserva
            // (ademas la clave primaria doble no lo dejaria)
            foreach (ClienteReserva existente in ReservaSeleccionada.ClientesReservas)
            {
                if (existente.IdCliente == IdClienteElegido)
                {
                    MessageBox.Show("Ese cliente ya está en la reserva");
                    return;
                }
            }

            ClienteReserva cr = new ClienteReserva();
            cr.IdCliente = IdClienteElegido;
            cr.IdReserva = ReservaSeleccionada.IdReserva;
            cr.EsTitular = EsTitular;
            _repoClientesReservas.Add(cr);

            Cargar();
            Nuevo();
        }

        // ELIMINAR. Clientes_Reservas.id_reserva tiene ON DELETE CASCADE: al borrar la
        // reserva MySQL borra solo sus filas de la tabla intermedia.
        // Pero Historial.id_reserva tiene ON DELETE RESTRICT: si la reserva esta en el
        // historial MySQL no deja borrarla y salta una excepcion, que capturamos.
        private void Eliminar()
        {
            if (MessageBox.Show("¿Borrar la reserva?", "Confirmar", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                _repoReservas.Delete(CopiaSinRelaciones(ReservaSeleccionada));
                Cargar();
                Nuevo();
            }
            catch (DbUpdateException)
            {
                MessageBox.Show("No se puede borrar: esta reserva está en el historial del hotel.");
            }
        }

        // =====================================================================
        //  COMUNICACION CON LA APLICACION 2 (Named Pipe + JSON)
        // =====================================================================

        private void CalcularPrecio()
        {
            Reserva r = ReservaSeleccionada;

            // 1. Rellenamos la peticion con los datos de la reserva.
            //    El id es R + numero de reserva + hora, por ejemplo "R4-101530",
            //    asi en el registro de la aplicacion 2 se distingue cada peticion.
            Peticion peticion = new Peticion();
            peticion.IdPeticion = "R" + r.IdReserva + "-" + DateTime.Now.ToString("HHmmss");
            peticion.TipoOperacion = "CALCULAR_PRECIO";
            peticion.FechaEntrada = r.FechaEntrada;
            peticion.FechaSalida = r.FechaSalida;
            peticion.TipoHabitacion = r.Habitacion.Tipo;
            peticion.PrecioNoche = r.Habitacion.Precio;
            peticion.Personas = r.Personas;

            try
            {
                // 2. SERIALIZAR: el objeto pasa a ser un texto JSON en una sola linea.
                //    Guardamos una copia en un archivo para poder entregarla.
                string jsonPeticion = JsonSerializer.Serialize(peticion);
                File.WriteAllText("peticion_enviada.json", jsonPeticion);

                // 3. Lo mandamos por la tuberia y nos quedamos esperando la respuesta
                Emisor emisor = new Emisor();
                string jsonRespuesta = emisor.EnviarYRecibir(jsonPeticion);
                File.WriteAllText("respuesta_recibida.json", jsonRespuesta);

                // 4. DESERIALIZAR: el texto JSON vuelve a ser un objeto Respuesta
                Respuesta respuesta = JsonSerializer.Deserialize<Respuesta>(jsonRespuesta);

                // 5. Si el calculo es correcto guardamos el precio en la base de datos
                //    (el enunciado pide guardar lo que devuelve la aplicacion 2)
                if (respuesta.Estado == "Correcto")
                {
                    Reserva datos = CopiaSinRelaciones(r);
                    datos.PrecioTotal = respuesta.Total;
                    _repoReservas.Update(datos);
                    Cargar();
                }

                MessageBox.Show(respuesta.Estado + "\n" + respuesta.Mensaje, "Respuesta del procesador");
            }
            catch (TimeoutException)
            {
                // Connect espera 3 segundos; si nadie escucha en la tuberia salta esto
                MessageBox.Show("No se puede conectar con el procesador. Abre primero Hotel_Procesador.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la comunicación: " + ex.Message);
            }
        }

        // Mandamos a proposito un texto que NO es JSON para comprobar que la
        // aplicacion 2 lo registra como "Error técnico" (salta una excepcion al deserializar).
        private void PruebaError()
        {
            try
            {
                Emisor emisor = new Emisor();
                string jsonRespuesta = emisor.EnviarYRecibir("esto no es un JSON");
                Respuesta respuesta = JsonSerializer.Deserialize<Respuesta>(jsonRespuesta);
                MessageBox.Show(respuesta.Estado + "\n" + respuesta.Mensaje, "Respuesta del procesador");
            }
            catch (TimeoutException)
            {
                MessageBox.Show("No se puede conectar con el procesador. Abre primero Hotel_Procesador.");
            }
        }
    }
}
