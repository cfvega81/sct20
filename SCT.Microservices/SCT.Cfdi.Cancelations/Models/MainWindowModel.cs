using SCT.Cfdi.Cancelations.Commands;
using SCT.Cfdi.Cancelations.Contracts;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;

namespace SCT.Cfdi.Cancelations.Models
{
    public class MainWindowModel : INotifyPropertyChanged, ISelectionPath, IRecoverXML, IVerifyCfdiStatus, ICancelarCFDIs, ICancelarNominas, IObtenerNominas
    {
        public event EventHandler<bool> Dispatcher;
        public event PropertyChangedEventHandler? PropertyChanged;
        public event EventHandler<string> PathChanged;
        public event EventHandler FilesChanged;

        string path;
        ObservableCollection<FileModel> files;
        Visibility isWaiting;
        bool isVerified;
        bool esNomina;

        public SelectPathCommand SelectPath { get; set; }
        public RecoverXMLCommand RecoverXML { get; set; }
        public CancelarCFDIsCommand CancelarCFDIs { get; set; }
        public ObtenerNominasCommand ObtenerNominas { get; set; }
        public CancelarNominasCommand CancelarNominas { get; set; }
        public VerifyCfdiStatusCommand VerifyCfdiStatus { get; set; }

        public string Path
        {
            get => path;
            set
            {
                if (path == value) return;
                path = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Path)));
                PathChanged?.Invoke(this, path);
            }
        }
        public ObservableCollection<FileModel> Files
        {
            get => files; 
            set
            {
                if (files == value) return;
                files = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Files)));
                FilesChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public Visibility IsWaiting
        {
            get => isWaiting;
            set
            {
                if (isWaiting == value) return;
                isWaiting = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsWaiting)));
            }
        }
        public bool IsVerified { 
            get => isVerified; 
            set
            {
                if (isVerified == value) return;
                isVerified = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsVerified)));
            }
        }
        public bool EsNomina
        {
            get => esNomina;
            set
            {
                if (esNomina == value) return;
                esNomina = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EsNomina)));
            }
        }

        public MainWindowModel(SelectPathCommand selectPathCommand, RecoverXMLCommand recoverXMLCommand, VerifyCfdiStatusCommand verifyCfdiStatus, CancelarCFDIsCommand cancelarCFDIs, ObtenerNominasCommand obtenerNominas, CancelarNominasCommand cancelarNominas)
        {
            IsVerified = false;
            EsNomina = false;
            IsWaiting = Visibility.Hidden;
            Files = new ObservableCollection<FileModel>();

            PathChanged += MainWindowModel_PathChanged;
            FilesChanged += MainWindowModel_FilesChanged;
            Files.CollectionChanged += Files_CollectionChanged;

            SelectPath = selectPathCommand;
            RecoverXML = recoverXMLCommand;
            VerifyCfdiStatus = verifyCfdiStatus;
            CancelarCFDIs = cancelarCFDIs;
            ObtenerNominas = obtenerNominas;
            CancelarNominas = cancelarNominas;
        }

        ~MainWindowModel()
        {
            PathChanged -= MainWindowModel_PathChanged;
            FilesChanged -= MainWindowModel_FilesChanged;
            Files.CollectionChanged -= Files_CollectionChanged;
        }

        public void FireDispatcher(bool isWaiting)
        {
            Dispatcher!(this, isWaiting);
        }

        private void MainWindowModel_PathChanged(object? sender, string e)
        {
            this.IsVerified = false;
            if (RecoverXML.CanExecute(this))
            {
                RecoverXML.Execute(this);
            }
        }

        private void MainWindowModel_FilesChanged(object? sender, EventArgs e)
        {
            if (this.EsNomina)
            {
                CancelarNominas.CanExecute(this);
            }
            else
            {
                if (VerifyCfdiStatus.CanExecute(this) && !this.IsVerified)
                {
                    VerifyCfdiStatus.Execute(this);
                }
                CancelarCFDIs.CanExecute(this);
            }
        }

        private void Files_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (this.EsNomina)
            {
                CancelarNominas.CanExecute(this);
            }
            else
            {
                CancelarCFDIs.CanExecute(this);
            }
        }
    }
}
