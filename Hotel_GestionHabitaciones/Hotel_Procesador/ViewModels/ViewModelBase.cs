using System.ComponentModel;

namespace Hotel_Procesador.ViewModels
{
    // Igual que en la aplicacion 1: avisa a la ventana cuando cambia una propiedad
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
