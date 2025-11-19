using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarDesasignacionUsuarioToRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        public event EventHandler Executed;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IDesasignarUsuarioToRol controller = parameter as IDesasignarUsuarioToRol;
            if (controller == null)
                return false;
            bool state = controller.UsuarioToRemoveSelected != null && controller.RolSelected != null;
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IDesasignarUsuarioToRol controller = parameter as IDesasignarUsuarioToRol;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(async () =>
            {
                try
                {
                    using (Data.UsersData data = new Data.UsersData(App.GetConfiguration()))
                    {
                        var id = await data.Query<User>().Where(e => e.Email == controller.UsuarioToRemoveSelected.Email).Select(e => e.UserId).FirstAsync();
                        await data.RemoveAsync(new UserRol
                        {
                            RolId = controller.RolSelected.Id,
                            UserId = id
                        });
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
