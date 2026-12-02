using System.Windows;
using Hotel_GestionHabitaciones.ViewModels;

namespace Hotel_GestionHabitaciones.Views
{
    public partial class ClienteView : Window
    {
        public ClienteView()
        {
            InitializeComponent();
            DataContext = new ClienteViewModel();   // une la ventana con su ViewModel
        }
    }
}
