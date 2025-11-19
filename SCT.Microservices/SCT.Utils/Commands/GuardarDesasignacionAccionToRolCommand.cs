using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarDesasignacionAccionToRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        public event EventHandler Executed;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IDesasignarAccionToRol controller = parameter as IDesasignarAccionToRol;
            if (controller == null)
                return false;
            bool state = controller.AccionToRemoveSelected != null && controller.RolSelected != null;
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IDesasignarAccionToRol controller = parameter as IDesasignarAccionToRol;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(async () =>
            {
                try
                {
                    using (Data.AccessesData data = new Data.AccessesData(App.GetConfiguration()))
                    {
                        var id = await data.Query<Access>().Where(e => e.Name == controller.AccionToRemoveSelected.Name).Select(e => e.AccessId).FirstAsync();
                        await data.RemoveAsync(new AccessRol
                        {
                            RolId = controller.RolSelected.Id,
                            AccessId = id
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
