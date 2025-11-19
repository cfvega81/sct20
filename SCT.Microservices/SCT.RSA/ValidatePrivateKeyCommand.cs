using System;
using System.Windows;
using System.Windows.Input;

namespace SCT.RSA
{
    public class ValidatePrivateKeyCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;
        private bool canExecute = false;

        public bool CanExecute(object parameter)
        {
            var model = parameter as IValidatePrivateKey;
            var canExecute =
                model != null
                && !string.IsNullOrWhiteSpace(model.KeyPath)
                && !string.IsNullOrWhiteSpace(model.KeyPass);
            if (this.canExecute != canExecute)
            {
                this.canExecute = canExecute;
                CanExecuteChanged?.Invoke(this, new EventArgs());
            }
            return canExecute;
        }

        public void Execute(object parameter)
        {
            var model = parameter as IValidatePrivateKey;
            if (model == null)
                return;

            var encrypt = new Encryption();
            try
            {
                var rsa = encrypt.GetKey(model.KeyPath, model.KeyPass);
                MessageBox.Show(rsa != null ? "Se abrio con exito" : "No se pudo abrir", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
