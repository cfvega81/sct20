using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using NLog;
using SCT.Common.Entities;

namespace SCT.Utils.Commands
{
    public class ObtenerUsuariosRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            return CanExecute<IObtenerUsuariosPorRol>(parameter);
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
            IObtenerUsuariosPorRol cnt = parameter as IObtenerUsuariosPorRol;
            if (cnt == null)
                return;
            cnt.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.UsersData data = new Data.UsersData(App.GetConfiguration()))
                    {
                        var q = from rr in data.Query<SCT.Common.Entities.UserRol>()
                                join r in data.Query<User>() on rr.UserId equals r.UserId
                                where rr.RolId == cnt.RolSelected.Id
                                orderby r.Email
                                select r;

                        cnt.UsuariosRol = new System.Collections.ObjectModel.ObservableCollection<Models.UsuarioModel>(q.Select(e => new Models.UsuarioModel
                        {
                            Email = e.Email
                        }));
                        cnt.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerUsuariosRolCommand");
                }
            });
        }
    }

}
