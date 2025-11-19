using Microsoft.EntityFrameworkCore;
using SCT.Cfdi.Cancelations.Contracts;
using SCT.Cfdi.Cancelations.Models;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ent = SCT.Common.Entities;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class ObtenerNominasCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        private readonly ISettingLogic settingLogic;
        private readonly ISCTData data;

        public ObtenerNominasCommand(ISettingLogic settingLogic, ISCTData data)
        {
            this.settingLogic = settingLogic;
            this.data = data;
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            var model = parameter as IObtenerNominas;
            if (model == null)
            {
                return;
            }
            model.EsNomina = true;
            model.IsWaiting = System.Windows.Visibility.Visible;

            var t = Task.Run(async () =>
            {
                return await obtener(model);
            });
            
            t.Wait();

            model.Files = new System.Collections.ObjectModel.ObservableCollection<FileModel>(t.Result);

            model.IsWaiting = System.Windows.Visibility.Hidden;
        }

        private async Task<List<FileModel>> obtener(IObtenerNominas model)
        {
            ContableModel contable = await getParams();

            var toCancel = (await this.data.Query<ent.Comprobante>().Where(e => e.Serie == contable.SerieLiquidacion && e.TipoComprobante == Constants.CFDI.VER_4_0.TDC.NOMINA)
                .ToListAsync())
                .Select(e =>
                {
                    return new Models.FileModel
                    {
                        Estatus = e.Estatus == ComprobanteEstatus.Cancelada ? Models.Estatus.Cancelada : Models.Estatus.Debe_Cancelarse,
                        FileName = "From DB",
                        Comments = "",
                        UUID = e.UUID
                    };
                }).ToList();

            return toCancel;
        }

        private async Task<ContableModel> getParams()
        {
            var contable = await settingLogic.ObtenerContable();

            return contable;
        }
    }

}
