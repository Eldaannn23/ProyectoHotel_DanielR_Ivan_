using System.Windows;
using Hotel_Procesador.ViewModels;

namespace Hotel_Procesador
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Al crear el ViewModel se carga el registro y se arranca el hilo de la tuberia
            DataContext = new MainViewModel();
        }
    }
}
