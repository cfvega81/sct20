using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarAsignacionRutaToRolCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        public event EventHandler Executed;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IAsignarRutaToRol controller = parameter as IAsignarRutaToRol;
            if (controller == null)
                return false;
            bool state = controller.RutaSelected != null && controller.RolSelected != null;
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IAsignarRutaToRol controller = parameter as IAsignarRutaToRol;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(async () =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        var id = await routesData.GetAllAsync().Where(e => e.Path == controller.RutaSelected.Path).Select(e => e.RouteId).FirstAsync();
                        var routeRol = new RouteRol
                        {
                            RouteId = id,
                            RolId = controller.RolSelected.Id
                        };
                        await routesData.RegisterAsync(routeRol);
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
