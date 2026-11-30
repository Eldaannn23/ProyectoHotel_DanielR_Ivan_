using System.Windows;
using Hotel_GestionHabitaciones.Views;

namespace Hotel_GestionHabitaciones
{
    // Codigo del menu principal. Aqui solo hay NAVEGACION (abrir y cerrar ventanas),
    // que es parte de la interfaz. La logica de los datos esta en los ViewModel.
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Owner = this hace que la ventana nueva sea "hija" del menu (sale centrada encima).
        // ShowDialog() la abre en modo MODAL: no se puede tocar el menu hasta cerrarla.
        // Asi evitamos tener abiertas dos ventanas de reservas a la vez, por ejemplo.
        private void Habitaciones_Click(object sender, RoutedEventArgs e)
        {
            HabitacionView ventana = new HabitacionView();
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void Clientes_Click(object sender, RoutedEventArgs e)
        {
            ClienteView ventana = new ClienteView();
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void Reservas_Click(object sender, RoutedEventArgs e)
        {
            ReservaView ventana = new ReservaView();
            ventana.Owner = this;
            ventana.ShowDialog();
        }

        private void AcercaDe_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Hotel - Gestión de Habitaciones\n" +
                            "Versión 1.0\n\n" +
                            "Autores: Daniel Redondo e Iván Segura\n" +
                            "2º DAM - Desafío PSP y DIN",
                            "Acerca de");
        }

        private void Salir_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
