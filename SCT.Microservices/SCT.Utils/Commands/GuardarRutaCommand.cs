using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarRutaCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IRuta controller = parameter as IRuta;
            if (controller == null)
                return false;
            bool state = controller.ModelSelected != null;
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IRuta controller = parameter as IRuta;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(async () =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        var info = routesData.GetAllAsync().Where(e => e.Path == controller.ModelSelected.Path).FirstOrDefault() ?? new Common.Entities.Route();

                        info.Path = controller.ModelSelected.Path;
                        info.Category = controller.ModelSelected.Category;
                        info.Description = controller.ModelSelected.Description;
                        info.Action = controller.ModelSelected.Action;

                        if (info.RouteId > 0)
                            await routesData.UpdateAsync(info);
                        else
                            await routesData.RegisterAsync(info);

                        var bData = routesData.GetData<Data.RolesData>();

                        var rol = bData.GetAllAsync().Where(e => e.Name == "Sys Admin").FirstOrDefault();

                        if (!bData.GetAllRoutesAsync().Where(e => e.RolId == rol.RolId && e.RouteId == info.RouteId).Any())
                        {
                            var accessRol = new RouteRol
                            {
                                RouteId = info.RouteId,
                                RolId = rol.RolId
                            };
                            await bData.RegisterAsync(accessRol);
                        }
                    }
                }
                catch (Exception) 
                {
                }
                finally
                {
                    controller.Esperar = System.Windows.Visibility.Collapsed;
                }
            });
        }
    }
}
