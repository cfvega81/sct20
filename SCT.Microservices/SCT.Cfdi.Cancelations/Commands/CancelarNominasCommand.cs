using SCT.Cfdi.Cancelations.Contracts;
using SCT.CFDI.Models.v4_0;
using SCT.Common.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SolucionFactible;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using SCT.Common;
using Microsoft.EntityFrameworkCore;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class CancelarNominasCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        private readonly ISettingLogic settingLogic;
        private readonly AppSettings appSettings;
        private readonly AppSecureSettings appSecureSettings;
        private readonly ISCTData data;

        public CancelarNominasCommand(ISettingLogic settingLogic, AppSettings appSettings, AppSecureSettings appSecureSettings, ISCTData data)
        {
            this.settingLogic = settingLogic;
            this.appSettings = appSettings;
            this.appSecureSettings = appSecureSettings;
            this.data = data;
        }

        private bool canExecute = false;

        public bool CanExecute(object parameter)
        {
            var model = parameter as ICancelarNominas;
            var _canExecute = model != null && model.Files.Any();
            if (_canExecute != canExecute)
            {
                canExecute = _canExecute;
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return canExecute;
        }

        public void Execute(object parameter)
        {
            var model = parameter as ICancelarNominas;
            if (model == null)
            {
                return;
            }
            model.IsWaiting = System.Windows.Visibility.Visible;

            Task.Run(async () =>
            {
                await cancel(model);
            }).Wait();

            model.IsWaiting = System.Windows.Visibility.Hidden;
        }

        private async Task cancel(ICancelarNominas model)
        {
            (KeyPassFEModel keypass, ContableModel contable) = await getParams();
            PAC pac = new PAC(keypass, contable, appSettings, appSecureSettings);

            var statusCancelados = new string[] { "200", "201", "211" };

            foreach (var item in model.Files)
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
                    var mot = new CancelarComprobanteModel
                    {
                        MotivoCancelacion = "03",
                        Motivo = "Se cancela por ser una operación incorrecta del sistema"
                    };
                    if (comprobante.Resultado.StatusUUID == "200" || comprobante.Resultado.StatusUUID == "201")
                    {
                        await MarcarComoCancelada(mot, comprobante);
                    }
                    else if (comprobante.Resultado.StatusUUID == "211")
                    {
                        await MarcarComoEnProcesoDeCancelacion(mot, comprobante);
                    }
                }
            }
        }

        private async Task<(KeyPassFEModel, ContableModel)> getParams()
        {
            var keypasscfg = await settingLogic.ObtenerKeyPassFE();
            var contable = await settingLogic.ObtenerContable();

            return (keypasscfg, contable);
        }

        private async Task<string> MarcarComoCancelada(CancelarComprobanteModel model, ComprobanteAbstract comprobante)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Resultado.UUID
                                          select e).FirstAsync();

            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Resultado.UUID
                                                      select e).ToArrayAsync();

            var fecha = DateTime.Today;
            var fechaInfo = await data.ObtenerFechaAsync(fecha);

            cfdi.Estatus = ComprobanteEstatus.Cancelada;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token != null).FirstOrDefaultAsync();
            ent.ComprobanteCancelado canc = new ent.ComprobanteCancelado
            {
                StatusUUID = comprobante.Resultado.StatusUUID,
                Mensaje = comprobante.Resultado.Mensaje,
                Status = comprobante.Resultado.Status,
                UUID = comprobante.Resultado.UUID,
                MotivoCancelacion = model.MotivoCancelacion,
                FechaCancelacionId = fechaInfo.DimensionFechaId,
                HoraCancelacion = fecha.TimeOfDay,
                Motivo = model.Motivo,
                Token = auth.Token,
                AuthorizationId = auth.AuthorizationId
            };

            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.RegisterAsync(canc);
            return comprobante.Resultado.Mensaje;
        }

        private async Task<string> MarcarComoEnProcesoDeCancelacion(CancelarComprobanteModel model, ComprobanteAbstract comprobante)
        {
            ent.Comprobante cfdi = await (from e in data.Query<ent.Comprobante>()
                                          where e.UUID == comprobante.Resultado.UUID
                                          select e).FirstAsync();

            ent.ComprobantePago[] cfdi_pagos = await (from e in data.Query<ent.ComprobantePago>()
                                                      where e.UUID_Comprobante == comprobante.Resultado.UUID
                                                      select e).ToArrayAsync();

            var fecha = DateTime.Today;
            var fechaInfo = await data.ObtenerFechaAsync(fecha);

            cfdi.Estatus = ComprobanteEstatus.EnProcesoCancelacion;
            var auth = await data.Query<ent.Authorization>().Where(e => e.Token != null).FirstOrDefaultAsync();
            ent.ComprobanteCancelado canc = new ent.ComprobanteCancelado
            {
                StatusUUID = comprobante.Resultado.StatusUUID,
                Mensaje = comprobante.Resultado.Mensaje,
                Status = comprobante.Resultado.Status,
                MotivoCancelacion = model.MotivoCancelacion,
                UUID = comprobante.Resultado.UUID,
                FechaCancelacionId = fechaInfo.DimensionFechaId,
                HoraCancelacion = fecha.TimeOfDay,
                Motivo = model.Motivo,
                Token = auth.Token,
                AuthorizationId = auth.AuthorizationId
            };
            cfdi_pagos = cfdi_pagos.Select(delegate (ent.ComprobantePago e)
            {
                e.Estatus = ComprobantePagoEstatus.ComprobanteEnProcesoCancelacion;
                return e;
            }).ToArray();
            await data.UpdateAsync(cfdi, (ent.Comprobante e) => e.Estatus);
            await data.UpdateManyAsync(cfdi_pagos, (ent.ComprobantePago e) => e.Estatus);
            await data.RegisterAsync(canc);
            return comprobante.Resultado.Mensaje;
        }
    }

}
