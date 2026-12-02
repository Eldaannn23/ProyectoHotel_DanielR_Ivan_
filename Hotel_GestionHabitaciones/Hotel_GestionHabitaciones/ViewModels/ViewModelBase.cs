using System.ComponentModel;

namespace Hotel_GestionHabitaciones.ViewModels
{
    // Clase base de todos nuestros ViewModel (igual que en el VideoClub).
    //
    // INotifyPropertyChanged es una interfaz de .NET que tiene un unico evento: PropertyChanged.
    // WPF se "suscribe" a ese evento en cada Binding. Cuando cambiamos una propiedad y
    // lanzamos el evento con su nombre, WPF vuelve a leer esa propiedad y repinta el control.
    // Sin esto, cambiar una propiedad en el codigo NO se veria en la ventana.
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // La llamamos en el set de cada propiedad con su nombre: OnPropertyChanged("Habitaciones").
        // El ?. es para que no pete si nadie esta suscrito todavia (PropertyChanged seria null).
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
