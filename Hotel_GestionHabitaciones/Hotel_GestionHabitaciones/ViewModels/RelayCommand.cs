using System.Windows.Input;

namespace Hotel_GestionHabitaciones.ViewModels
{
    // COMANDO para los botones (el mismo que en el VideoClub).
    // En MVVM los botones no usan Click (eso seria codigo en la ventana): usan
    // Command="{Binding GuardarCommand}" y el comando ejecuta un metodo del ViewModel.
    // ICommand obliga a tener Execute, CanExecute y el evento CanExecuteChanged.
    public class RelayCommand : ICommand
    {
        // Action<object> = un metodo que recibe un object y no devuelve nada (lo que hace el boton)
        private readonly Action<object> _execute;

        // Predicate<object> = un metodo que devuelve bool. Si devuelve false,
        // WPF DESACTIVA el boton solo (se ve en gris). Puede ser null = siempre activo.
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        // CommandManager.RequerySuggested salta cuando WPF cree que algo ha cambiado
        // (un clic, escribir...). Asi WPF vuelve a preguntar CanExecute y activa o
        // desactiva el boton sin que tengamos que avisar nosotros.
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
