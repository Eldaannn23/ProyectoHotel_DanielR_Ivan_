using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Hotel_GestionHabitaciones.Data;
using Hotel_GestionHabitaciones.Models;

namespace Hotel_GestionHabitaciones.ViewModels
{
    // VIEWMODEL de la ventana de Habitaciones (HabitacionView).
    // Aqui esta toda la logica: cargar, crear, modificar y borrar habitaciones.
    // La ventana no tiene codigo, solo Bindings a estas propiedades y comandos.
    public class HabitacionViewModel : ViewModelBase
    {
        private readonly GenericRepository<Habitacion> _repo = new GenericRepository<Habitacion>();

        // ObservableCollection en vez de List: avisa SOLA a la ventana cuando
        // añadimos o quitamos elementos, y el DataGrid se repinta sin hacer nada mas.
        private ObservableCollection<Habitacion> _habitaciones;
        public ObservableCollection<Habitacion> Habitaciones
        {
            get { return _habitaciones; }
            set { _habitaciones = value; OnPropertyChanged(nameof(Habitaciones)); }
        }

        // Listas fijas para el ComboBox del tipo y el ListBox del estado
        public List<string> Tipos { get; } = new List<string> { "Individual", "Doble", "Familiar", "Suite" };
        public List<string> Estados { get; } = new List<string> { "Disponible", "Ocupada", "Mantenimiento" };

        // Habitacion seleccionada en el DataGrid (SelectedItem, TwoWay).
        // El formulario de la izquierda tambien esta enlazado a ella, asi que al
        // pinchar una fila sus datos aparecen solos en los TextBox.
        private Habitacion _habitacionSeleccionada;
        public Habitacion HabitacionSeleccionada
        {
            get { return _habitacionSeleccionada; }
            set { _habitacionSeleccionada = value; OnPropertyChanged(nameof(HabitacionSeleccionada)); }
        }

        public ICommand NuevoCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EliminarCommand { get; }

        public HabitacionViewModel()
        {
            // "_ =>" es una lambda: el comando recibe un parametro que no usamos (por eso "_")
            NuevoCommand = new RelayCommand(_ => Nuevo());
            GuardarCommand = new RelayCommand(_ => Guardar(), _ => HabitacionSeleccionada != null);
            EliminarCommand = new RelayCommand(_ => Eliminar(), _ => HabitacionSeleccionada != null && HabitacionSeleccionada.IdHabitacion != 0);

            Cargar();
            Nuevo();   // empezamos con el formulario preparado para una habitacion nueva
        }

        // CARGAR: SELECT de todas las habitaciones, ordenadas por numero con OrderBy (LINQ)
        private void Cargar()
        {
            try
            {
                Habitaciones = new ObservableCollection<Habitacion>(_repo.GetAll().OrderBy(h => h.Numero));
            }
            catch (Exception ex)
            {
                // Lo normal es que salte si MySQL esta apagado o la contraseña no es la buena
                MessageBox.Show("No se ha podido conectar con la base de datos:\n" + ex.Message);
                Habitaciones = new ObservableCollection<Habitacion>();
            }
        }

        // NUEVO: un objeto vacio con IdHabitacion = 0. Ese 0 es lo que usamos despues
        // para saber si al guardar hay que hacer INSERT (0) o UPDATE (cualquier otro).
        private void Nuevo()
        {
            HabitacionSeleccionada = new Habitacion();
        }

        // VALIDAR antes de guardar. Devuelve false y avisa si algo no tiene sentido.
        private bool Validar()
        {
            Habitacion h = HabitacionSeleccionada;

            if (h.Numero <= 0)
            {
                MessageBox.Show("El número de habitación tiene que ser mayor que 0");
                return false;
            }
            if (string.IsNullOrWhiteSpace(h.Tipo))
            {
                MessageBox.Show("Elige el tipo de habitación");
                return false;
            }
            if (h.Precio <= 0)
            {
                MessageBox.Show("El precio por noche no puede ser 0 ni negativo");
                return false;
            }

            // El numero no se puede repetir. Any() devuelve true si ALGUNA habitacion cumple
            // la condicion. Comparamos tambien el id para que, al modificar, la habitacion
            // no se encuentre a si misma y diga que esta repetida.
            using (HotelContext context = new HotelContext())
            {
                bool repetido = context.Habitaciones.Any(x => x.Numero == h.Numero && x.IdHabitacion != h.IdHabitacion);
                if (repetido)
                {
                    MessageBox.Show("Ya existe una habitación con el número " + h.Numero);
                    return false;
                }
            }
            return true;
        }

        // GUARDAR: si el id es 0 es nueva (INSERT), si no ya existia (UPDATE)
        private void Guardar()
        {
            if (!Validar()) return;

            try
            {
                if (HabitacionSeleccionada.IdHabitacion == 0)
                    _repo.Add(HabitacionSeleccionada);
                else
                    _repo.Update(HabitacionSeleccionada);

                Cargar();
                Nuevo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ELIMINAR. En nuestra base de datos Reservas.id_habitacion tiene ON DELETE RESTRICT:
        // MySQL NO deja borrar una habitacion que tenga reservas. Lo comprobamos antes
        // para enseñar un mensaje claro en vez del error de MySQL.
        private void Eliminar()
        {
            Habitacion h = HabitacionSeleccionada;

            using (HotelContext context = new HotelContext())
            {
                if (context.Reservas.Any(r => r.IdHabitacion == h.IdHabitacion))
                {
                    MessageBox.Show("No se puede borrar la habitación " + h.Numero + " porque tiene reservas.");
                    return;
                }
            }

            // MessageBox con Si/No, como en GestionContactos
            MessageBoxResult respuesta = MessageBox.Show("¿Seguro que quieres borrar la habitación " + h.Numero + "?",
                                                         "Confirmar", MessageBoxButton.YesNo);
            if (respuesta == MessageBoxResult.Yes)
            {
                _repo.Delete(h);
                Cargar();
                Nuevo();
            }
        }
    }
}
