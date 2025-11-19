using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using NLog;
using SCT.Common.Entities;

namespace SCT.Utils.Commands
{
    public class ObtenerAccionesNoRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecute;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerAccionesNoRol>(parameter);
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
            IObtenerAccionesNoRol cnt = parameter as IObtenerAccionesNoRol;
            if (cnt == null)
                return;
            cnt.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.AccessesData accessesData = new Data.AccessesData(App.GetConfiguration()))
                    {
                        var ids = accessesData.Query<SCT.Common.Entities.AccessRol>().Where(e => e.RolId == cnt.RolSelected.Id).Select(e => e.AccessId).ToList();

                        var q = from r in accessesData.Query<Access>()
                                where !ids.Contains(r.AccessId)
                                orderby r.Name
                                select r;

                        cnt.AccionesNoRol = new System.Collections.ObjectModel.ObservableCollection<Models.AccionModel>(q.Select(e => new Models.AccionModel
                        {
                            Description = e.Description,
                             Name= e.Name
                        }));
                        cnt.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerAccionesNoRolCommand");
                }
            });
        }
    }
}
