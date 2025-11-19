using Microsoft.Extensions.Configuration;
using SCT.Utils.Contracts;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows.Input;
using System.Threading.Tasks;
using NLog;

namespace SCT.Utils.Commands
{
    public class ObtenerRutasCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private bool canExecute;

        public bool CanExecute(object parameter)
        {
            var model = parameter as IObtenerRutas;
            var _canExecute = model != null;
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
            IObtenerRutas rutas = parameter as IObtenerRutas;
            if (rutas == null)
                return;
            rutas.Esperar = System.Windows.Visibility.Visible;
            Task.Run(() =>
            {
                try
                {
                    using (Data.RoutesData routesData = new Data.RoutesData(App.GetConfiguration()))
                    {
                        rutas.Datos = new System.Collections.ObjectModel.ObservableCollection<Models.RutaModel>(routesData.GetAllAsync().Select(e => new Models.RutaModel
                        {
                            Action = e.Action,
                            Category = e.Category,
                            Description = e.Description,
                            Path = e.Path
                        }).OrderBy(e => e.Path).ToArray());
                        rutas.Esperar = System.Windows.Visibility.Collapsed;
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "ObtenerRutasCommand");
                }
            });
        }
    }
}
