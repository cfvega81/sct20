using Microsoft.Windows.Input;
using SCT.Cfdi.Cancelations.Contracts;
using SCT.Cfdi.Cancelations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class RecoverXMLCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        private bool canExecute = false;

        public bool CanExecute(object? parameter)
        {
            var model = parameter as IRecoverXML;
            var _canExecute = model != null;
            if (_canExecute)
            {
                _canExecute = !string.IsNullOrWhiteSpace(model.Path);
            }

            if (_canExecute != canExecute)
            {
                canExecute = _canExecute;
                CanExecuteChanged?.Invoke(this, new EventArgs());
            }
            return canExecute;
        }

        public async void Execute(object? parameter)
        {
            var model = parameter as IRecoverXML;
            if (model == null)
            {
                return;
            }

            model.FireDispatcher(true);
            var files = System.IO.Directory.GetFiles(model.Path, "*.xml", System.IO.SearchOption.AllDirectories).Select(e =>
            {
                return new FileModel
                {
                    FileName = e,
                    Estatus = Estatus.Debe_Cancelarse
                };
            }).ToArray();
            model.Files = new System.Collections.ObjectModel.ObservableCollection<FileModel>(files);
            model.FireDispatcher(false);
        }
    }
}
