using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using NLog;

namespace SCT.Utils.Commands
{
    public class ObtenerRutasNoRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerRutasNoRol>(parameter);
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
            IObtenerRutasNoRol cnt = parameter as IObtenerRutasNoRol;
            if (cnt == null)
                return;
            cnt.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        var ids = routesData.Query<SCT.Common.Entities.RouteRol>().Where(e => e.RolId == cnt.RolSelected.Id).Select(e => e.RouteId).ToList();

                        var q = from r in routesData.GetAllAsync()
                                where !ids.Contains(r.RouteId)
                                orderby r.Path
                                select r;

                        cnt.RutasNoRol = new System.Collections.ObjectModel.ObservableCollection<Models.RutaModel>(q.Select(e => new Models.RutaModel
                        {
                            Action = e.Action,
                            Category = e.Category,
                            Description = e.Description,
                            Path = e.Path
                        }));
                        cnt.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerRutasNoRolCommand");
                }
            });
        }
    }

}
