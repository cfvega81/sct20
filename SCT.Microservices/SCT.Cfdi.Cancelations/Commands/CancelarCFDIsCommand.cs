using SCT.Cfdi.Cancelations.Contracts;
using SCT.CFDI.Models.v4_0;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SolucionFactible;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class CancelarCFDIsCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        bool canExecuted = false;

        private readonly ISettingLogic settingLogic;
        private readonly AppSettings appSettings;
        private readonly AppSecureSettings appSecureSettings;

        public CancelarCFDIsCommand(ISettingLogic settingLogic, AppSettings appSettings, AppSecureSettings appSecureSettings)
        {
            this.settingLogic = settingLogic;
            this.appSettings = appSettings;
            this.appSecureSettings = appSecureSettings; 
        }

        public bool CanExecute(object parameter)
        {
            var model = parameter as ICancelarCFDIs;
            var _canExecuted = model != null;

            if (_canExecuted)
            {
                _canExecuted = model.Files != null && model.Files.Where(e => e.Estatus == Models.Estatus.Debe_Cancelarse).Any();
            }

            if (_canExecuted != canExecuted) { 
                canExecuted = _canExecuted;
                this.CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return canExecuted;
        }

        public void Execute(object parameter)
        {
            var model = parameter as ICancelarCFDIs;
            if (model == null)
            {
                return;
            }
            model.IsWaiting =  System.Windows.Visibility.Visible;

            Task.Run(async () =>
            {
                await cancel(model);
            }).Wait();

            model.IsWaiting =  System.Windows.Visibility.Hidden;
        }

        private async Task cancel(ICancelarCFDIs model)
        {
            var toCancel = model.Files.Where(e => e.Estatus == Models.Estatus.Debe_Cancelarse).ToList();
            (KeyPassFEModel keypass, ContableModel contable) = await getParams();
            PAC pac = new PAC(keypass, contable, appSettings, appSecureSettings);

            var statusCancelados = new string[] { "200", "201", "211" };

            foreach (var item in toCancel)
            {
                var comprobante = new Comprobante()
                {
                    Resultado = new Common.Models.CFDI.ResultadoTimbrado
                    {
                        UUID = item.UUID
                    }
                };

                await foreach (var timbrado in pac.Cancelar(comprobante, "03"))
                {
                    comprobante.Resultado = timbrado;
                }

                item.Comments = comprobante.Resultado.Mensaje;
                
                if (statusCancelados.Contains(comprobante.Resultado.StatusUUID))
                {
                    item.Estatus = Models.Estatus.Cancelada;
                }
            }


        }

        private async Task<(KeyPassFEModel, ContableModel)> getParams()
        {
            var keypasscfg = await settingLogic.ObtenerKeyPassFE();
            var contable = await settingLogic.ObtenerContable();

            return (keypasscfg, contable);
        }
    }

}
