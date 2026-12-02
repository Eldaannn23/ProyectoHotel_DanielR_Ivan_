using System.Windows;
using Hotel_GestionHabitaciones.ViewModels;

namespace Hotel_GestionHabitaciones.Views
{
    public partial class ReservaView : Window
    {
        public ReservaView()
        {
            InitializeComponent();
            DataContext = new ReservaViewModel();   // une la ventana con su ViewModel
        }
    }
}
