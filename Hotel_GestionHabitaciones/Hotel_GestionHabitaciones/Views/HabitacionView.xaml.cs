using System.Windows;
using Hotel_GestionHabitaciones.ViewModels;

namespace Hotel_GestionHabitaciones.Views
{
    public partial class HabitacionView : Window
    {
        public HabitacionView()
        {
            InitializeComponent();

            // DataContext = el objeto del que salen TODOS los {Binding} de esta ventana.
            // Es lo que une la Vista con su ViewModel en MVVM.
            DataContext = new HabitacionViewModel();
        }
    }
}
