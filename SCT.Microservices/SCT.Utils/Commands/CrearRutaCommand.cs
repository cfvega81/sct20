using SCT.Utils.Contracts;
using System;
using System.Windows.Input;
using System.Threading.Tasks;

namespace SCT.Utils.Commands
{
    public class CrearRutaCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecute;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            IRuta controller = parameter as IRuta;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            controller.Datos.Add(new Models.RutaModel());
            controller.Esperar = System.Windows.Visibility.Collapsed;
        }
    }
}
