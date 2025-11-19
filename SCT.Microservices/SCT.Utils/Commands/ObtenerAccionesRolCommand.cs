using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using NLog;
using SCT.Data;

namespace SCT.Utils.Commands
{
    public class ObtenerAccionesRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecute;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerAccionesPorRol>(parameter);
        }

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
            IObtenerAccionesPorRol cnt = parameter as IObtenerAccionesPorRol;
            if (cnt == null)
                return;
            cnt.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (var data = new Data.AccessesData(App.GetConfiguration()))
                    {
                        var q = from ar in data.Query<SCT.Common.Entities.AccessRol>()
                                join a in data.Query<Common.Entities.Access>() on ar.AccessId equals a.AccessId
                                where ar.RolId == cnt.RolSelected.Id
                                orderby a.Name
                                select a;

                        cnt.AccionesRol = new System.Collections.ObjectModel.ObservableCollection<Models.AccionModel>(q.Select(e => new Models.AccionModel
                        {
                            Description = e.Description,
                            Name = e.Name
                        }));
                        cnt.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerAccionesRolCommand");
                }
            });
        }
    }

}
