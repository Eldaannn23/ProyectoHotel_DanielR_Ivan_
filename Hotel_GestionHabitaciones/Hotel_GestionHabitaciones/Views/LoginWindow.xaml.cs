using System.Windows;

namespace Hotel_GestionHabitaciones.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            txtUsuario.Focus();   // para poder escribir nada mas abrir, sin hacer clic
        }

        private void Entrar_Click(object sender, RoutedEventArgs e)
        {
            // Primero comprobamos que no esten vacios
            if (txtUsuario.Text.Trim() == "" || txtPassword.Password == "")
            {
                txtError.Text = "Escribe el usuario y la contraseña";
                return;
            }

            // Usuario y contraseña fijos (admin / 1234). Del PasswordBox se lee .Password, no .Text
            if (txtUsuario.Text.Trim() == "admin" && txtPassword.Password == "1234")
            {
                // Abrimos el menu principal y cerramos el login.
                // Hay que hacer Show() de la nueva ANTES de Close(): si cerramos primero la unica
                // ventana abierta, la aplicacion entera se cierra.
                MainWindow menu = new MainWindow();
                menu.Show();
                Close();
            }
            else
            {
                txtError.Text = "Usuario o contraseña incorrectos";
                txtPassword.Clear();
            }
        }
    }
}
