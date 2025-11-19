using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;

namespace SCT.Utils.Commands
{
    public class ObtenerAccionesCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerAcciones>(parameter);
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
            IObtenerAcciones rutas = parameter as IObtenerAcciones;
            if (rutas == null)
                return;
            rutas.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        rutas.Datos = new System.Collections.ObjectModel.ObservableCollection<Models.AccionModel>(routesData.GetAllAccessAsync().Select(e => new Models.AccionModel
                        {
                            Name = e.Name,
                            Description = e.Description,
                        }));
                    }
                }
                catch (Exception)
                {

                }
                finally
                {
                    rutas.Esperar = System.Windows.Visibility.Collapsed;
                }
            });
        }
    }
}
