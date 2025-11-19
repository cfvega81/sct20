using SCT.Common.Entities;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Utils.Commands
{
    public class GuardarAccionCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private bool state;

        public bool CanExecute(object parameter)
        {
            IAccion controller = parameter as IAccion;
            if (controller == null)
                return false;
            bool state = controller.ModelSelected != null && !string.IsNullOrWhiteSpace(controller.ModelSelected.Description) && !string.IsNullOrWhiteSpace(controller.ModelSelected.Name);
            if (state != this.state)
            {
                this.state = state;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return state;
        }

        public void Execute(object parameter)
        {
            IAccion controller = parameter as IAccion;
            if (controller == null)
                return;
            controller.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        var info = routesData.GetAllAccessAsync().Where(e => e.Name == controller.ModelSelected.Name).FirstOrDefault() ?? new Common.Entities.Access();

                        info.Name = controller.ModelSelected.Name;
                        info.Description = controller.ModelSelected.Description;

                        Task task = info.AccessId > 0 ? routesData.UpdateAsync(info) : routesData.RegisterAsync(info);

                        task.Wait();

                        var bData = routesData.GetData<Data.RolesData>();

                        var rol = bData.GetAllAsync().Where(e => e.Name == "Sys Admin").FirstOrDefault();

                        if (!bData.GetAllAccessesAsync().Where(e => e.RolId == rol.RolId && e.AccessId == info.AccessId).Any())
                        {
                            var accessRol = new AccessRol
                            {
                                AccessId = info.AccessId,
                                RolId = rol.RolId
                            };
                            task = bData.RegisterAsync(accessRol);

                            task.Wait();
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
