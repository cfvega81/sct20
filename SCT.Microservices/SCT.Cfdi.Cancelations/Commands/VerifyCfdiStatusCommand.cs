using SCT.Cfdi.Cancelations.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class VerifyCfdiStatusCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        private bool canExecute = false;
        private readonly ISCTData data;

        public VerifyCfdiStatusCommand(ISCTData data)
        {
            this.data = data;
        }

        public bool CanExecute(object? parameter)
        {
            var model = parameter as IVerifyCfdiStatus;
            var _canExecute = model != null;
            if (_canExecute)
            {
                _canExecute = model.Files != null && model.Files.Any();
            }

            if (_canExecute != canExecute)
            {
                canExecute = _canExecute;
                CanExecuteChanged?.Invoke(this, new EventArgs());
            }
            return _canExecute;
        }

        public void Execute(object? parameter)
        {
            var model = parameter as IVerifyCfdiStatus;
            if (model == null)
            {
                return;
            }
            model.EsNomina = false;
            model.FireDispatcher(true);

            var documents = model.Files.Select(e => new { e.FileName, cfdi = LoadCfdi(e.FileName) });
            var node_uuids = from x in documents
                             select new { x.FileName, nodes = x.cfdi.Descendants() };
            var uuids = node_uuids.Select(e => new { e.FileName, uuid = e.nodes.Attributes("UUID").FirstOrDefault() })
                .Where(e => e != null)
                .Select(e => new { e.FileName, uuid = new Guid(e.uuid.Value) }).ToList();
            var _uuids = uuids.Select(e => e.uuid).ToList();
            var cfdis = data.Query<ent.Comprobante>().Where(e => e.Estatus ==  Common.Models.ComprobanteEstatus.Generada && _uuids.Contains(e.UUID)).ToList();

            foreach (var uuid in uuids)
            {
                var fn = model.Files.Where(e => e.FileName == uuid.FileName).FirstOrDefault();
                if (cfdis.Where(e => e.UUID == uuid.uuid).Any())
                {
                    if (fn != null)
                    {
                        fn.Estatus = Models.Estatus.Activa;
                    }
                }
                fn.UUID = uuid.uuid;
            }

            model.IsVerified = true;
            model.Files = new System.Collections.ObjectModel.ObservableCollection<Models.FileModel>(model.Files.ToArray());

            model.FireDispatcher(false);

        }

        XElement LoadCfdi(string fileName)
        {
            return XDocument.Load(fileName).Root;
        }
    }
}
