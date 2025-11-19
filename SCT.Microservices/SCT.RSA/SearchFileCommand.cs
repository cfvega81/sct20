using Microsoft.Win32;
using System;
using System.Windows.Input;

namespace SCT.RSA
{
    public class SearchFileCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter)
        {
            var _canExecute = (parameter as ISearchFile) != null;
            if (_canExecute)
            {
                CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            }
            return _canExecute;
        }

        public void Execute(object parameter)
        {
            var model = parameter as ISearchFile;
            if (model == null)
                return;
            var ofd = new OpenFileDialog();
            ofd.Multiselect = false;
            ofd.Filter = model.Extension;
            var result = ofd.ShowDialog();
            if (result.HasValue && result.Value)
            {
                model.KeyPath = ofd.FileName;
            }

        }
    }
}
