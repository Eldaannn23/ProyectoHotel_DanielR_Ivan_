using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using Hotel_GestionHabitaciones.Data;
using Hotel_GestionHabitaciones.Models;

namespace Hotel_GestionHabitaciones.ViewModels
{
    // VIEWMODEL de la ventana de Clientes (ClienteView). Misma estructura que el
    // ClienteViewModel del VideoClub: repositorio, lista, seleccionado y 3 comandos.
    public class ClienteViewModel : ViewModelBase
    {
        private readonly GenericRepository<Cliente> _repo = new GenericRepository<Cliente>();

        private ObservableCollection<Cliente> _clientes;
        public ObservableCollection<Cliente> Clientes
        {
            get { return _clientes; }
            set { _clientes = value; OnPropertyChanged(nameof(Clientes)); }
        }

        private Cliente _clienteSeleccionado;
        public Cliente ClienteSeleccionado
        {
            get { return _clienteSeleccionado; }
            set { _clienteSeleccionado = value; OnPropertyChanged(nameof(ClienteSeleccionado)); }
        }

        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCommand { get; }

        public ClienteViewModel()
        {
            NuevoCommand = new RelayCommand(_ => Nuevo());
            GuardarCommand = new RelayCommand(_ => Guardar(), _ => ClienteSeleccionado != null);
            EliminarCommand = new RelayCommand(_ => Eliminar(), _ => ClienteSeleccionado != null && ClienteSeleccionado.IdCliente != 0);

            Cargar();
            Nuevo();
        }

        private void Cargar()
        {
            try
            {
                Clientes = new ObservableCollection<Cliente>(_repo.GetAll().OrderBy(c => c.Nombre));
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se ha podido conectar con la base de datos:\n" + ex.Message);
                Clientes = new ObservableCollection<Cliente>();
            }
        }

        private void Nuevo()
        {
            ClienteSeleccionado = new Cliente();
        }

        private bool Validar()
        {
            Cliente c = ClienteSeleccionado;

            // Si viene un null de la base de datos lo cambiamos por "" para poder usar Length
            if (c.Dni == null) c.Dni = "";
            if (c.Nombre == null) c.Nombre = "";
            if (c.Telefono == null) c.Telefono = "";
            if (c.Email == null) c.Email = "";

            // Regex (como en GestionContactos): ^ y $ son el principio y el final del texto,
            // \d{8} son 8 numeros seguidos y [A-Za-z] una letra. Asi el DNI es 8 numeros + letra.
            if (!Regex.IsMatch(c.Dni, @"^\d{8}[A-Za-z]$"))
            {
                MessageBox.Show("El DNI tiene que tener 8 números y una letra (ejemplo: 12345678A)");
                return false;
            }
            if (c.Nombre.Trim() == "")
            {
                MessageBox.Show("El nombre no puede estar vacío");
                return false;
            }
            // El telefono no es obligatorio, pero si lo escriben tienen que ser 9 numeros
            if (c.Telefono != "" && !Regex.IsMatch(c.Telefono, @"^\d{9}$"))
            {
                MessageBox.Show("El teléfono tiene que tener 9 números");
                return false;
            }
            if (!c.Email.Contains("@"))
            {
                MessageBox.Show("El email no es válido");
                return false;
            }

            // El DNI no se puede repetir (mismo truco del id que en habitaciones)
            using (HotelContext context = new HotelContext())
            {
                if (context.Clientes.Any(x => x.Dni == c.Dni && x.IdCliente != c.IdCliente))
                {
                    MessageBox.Show("Ya hay un cliente con el DNI " + c.Dni);
                    return false;
                }
            }
            return true;
        }

        private void Guardar()
        {
            if (!Validar()) return;

            try
            {
                if (ClienteSeleccionado.IdCliente == 0)
                    _repo.Add(ClienteSeleccionado);
                else
                    _repo.Update(ClienteSeleccionado);

                Cargar();
                Nuevo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // En Clientes_Reservas, id_cliente tiene ON DELETE RESTRICT: no se puede borrar
        // un cliente que este en alguna reserva. Lo comprobamos antes de intentarlo.
        private void Eliminar()
        {
            Cliente c = ClienteSeleccionado;

            using (HotelContext context = new HotelContext())
            {
                if (context.ClientesReservas.Any(cr => cr.IdCliente == c.IdCliente))
                {
                    MessageBox.Show("No se puede borrar a " + c.Nombre + " porque tiene reservas.");
                    return;
                }
            }

            if (MessageBox.Show("¿Borrar a " + c.NombreCompleto + "?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _repo.Delete(c);
                Cargar();
                Nuevo();
            }
        }
    }
}
