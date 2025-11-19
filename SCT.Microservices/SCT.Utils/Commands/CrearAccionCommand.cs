using SCT.Utils.Contracts;
using System;
using System.Windows.Input;
using System.Threading.Tasks;

namespace SCT.Utils.Commands
{
    public class CrearAccionCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecute;

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            IAccion controller = parameter as IAccion;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            controller.ModelSelected = new Models.AccionModel();
            controller.Esperar = System.Windows.Visibility.Collapsed;
            IObtenerAcciones acciones = parameter as IObtenerAcciones;
            acciones.Datos.Add(controller.ModelSelected);
        }
    }
}
