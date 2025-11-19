using NLog;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class ObtenerRolesCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerRoles>(parameter);
        }

        bool canExecute;
        bool CanExecute<T>(object parameter)
        {
            var _canExecute = ((T)parameter) != null;
            if (_canExecute != canExecute)
            {
                canExecute = _canExecute;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return _canExecute;
        }


        public void Execute(object parameter)
        {
            var logger = LogManager.GetCurrentClassLogger();
            IObtenerRoles controller = parameter as IObtenerRoles;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.RolesData rolesData = new Data.RolesData(App.GetConfiguration()))
                    {
                        controller.Roles = new System.Collections.ObjectModel.ObservableCollection<Models.RolModel>(rolesData.GetAllAsync().Select(e => new Models.RolModel
                        {
                            Id = e.RolId,
                            Nombre = e.Name
                        }));
                        controller.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerRolesCommand");
                }
            });
        }
    }
}
