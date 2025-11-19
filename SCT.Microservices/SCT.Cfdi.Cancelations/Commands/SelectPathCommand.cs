using Microsoft.Win32;
using SCT.Cfdi.Cancelations.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Forms;

namespace SCT.Cfdi.Cancelations.Commands
{
    public class SelectPathCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public void Execute(object? parameter)
        {
            var model = parameter as ISelectionPath;
            if (model == null)
            {
                return;
            }
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                model.Path = dialog.SelectedPath;
            }
        }
    }
}
