using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarAsignacionUsuarioToRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        public event EventHandler Executed;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IAsignarUsuarioToRol controller = parameter as IAsignarUsuarioToRol;
            if (controller == null)
                return false;
            bool state = controller.UsuarioSelected != null && controller.RolSelected != null;
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IAsignarUsuarioToRol controller = parameter as IAsignarUsuarioToRol;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(async () =>
            {
                try
                {
                    using (Data.AccessesData data = new Data.AccessesData(App.GetConfiguration()))
                    {
                        var id = await data.Query<User>().Where(e => e.Email == controller.UsuarioSelected.Email).Select(e => e.UserId).FirstAsync();
                        var entity = new UserRol
                        {
                            UserId = id,
                            RolId = controller.RolSelected.Id
                        };
                        await data.RegisterAsync(entity);
                    }
                }
                catch (Exception)
                {

                }
                finally
                {
                    Executed?.Invoke(this, EventArgs.Empty);
                    controller.Esperar = System.Windows.Visibility.Collapsed;
                }
            });
        }
    }

}
