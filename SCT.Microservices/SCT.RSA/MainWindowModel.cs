using System.ComponentModel;

namespace SCT.RSA
{
    public class MainWindowModel : INotifyPropertyChanged, ISearchFile, IValidatePrivateKey
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public MainWindowModel()
        {
            this.Extension = "Archivo de llave privada|*.key";
            SearchFile = new SearchFileCommand();
            ValidatePrivateKey = new ValidatePrivateKeyCommand();
            this.PropertyChanged += MainWindowModel_PropertyChanged;
        }

        private void MainWindowModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ValidatePrivateKey?.CanExecute(this);
        }

        string keyPath;
        public string KeyPath
        {
            get { return keyPath; }
            set
            {
                if (keyPath != value)
                {
                    keyPath = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(KeyPath)));
                }
            }
        }

        string extension;
        public string Extension
        {
            get { return extension; }
            set
            {
                if (extension != value)
                {
                    extension = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Extension)));
                }
            }
        }

        string keyPass;
        public string KeyPass
        {
            get { return keyPass; }
            set
            {
                if (keyPass != value)
                {
                    keyPass = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(KeyPass)));
                }
            }
        }

        public SearchFileCommand SearchFile { get; set; }
        public ValidatePrivateKeyCommand ValidatePrivateKey { get; set; }
    }
}
