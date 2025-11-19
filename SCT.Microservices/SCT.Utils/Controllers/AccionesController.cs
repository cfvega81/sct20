using SCT.Utils.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace SCT.Utils.Controllers
{
    public class AccionesController : INotifyPropertyChanged, IObtenerAcciones, IAccion, IDisposable
    {
        public AccionesController()
        {
            ObtenerAcciones = new Commands.ObtenerAccionesCommand();
            CrearAccion = new Commands.CrearAccionCommand();
            GuardarAccion = new Commands.GuardarAccionCommand();
            GenerarJSON = new Commands.GenerateJSONCommand();
        }
        public void Dispose()
        {
            if (modelSelected != null) modelSelected.PropertyChanged -= ModelSelected_PropertyChanged;
            ObtenerAcciones = null;
            CrearAccion = null;
            GuardarAccion = null;
            GenerarJSON = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private Models.AccionModel modelSelected;
        public Models.AccionModel ModelSelected
        {
            get => modelSelected; 
            set
            {
                if (modelSelected != null) modelSelected.PropertyChanged -= ModelSelected_PropertyChanged;
                modelSelected = value;
                if (modelSelected != null) modelSelected.PropertyChanged += ModelSelected_PropertyChanged;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ModelSelected"));
                GuardarAccion.CanExecute(this);
            }
        }

        private void ModelSelected_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            GuardarAccion.CanExecute(this);
        }

        private System.Collections.ObjectModel.ObservableCollection<Models.AccionModel> datos;
        public System.Collections.ObjectModel.ObservableCollection<Models.AccionModel> Datos
        {
            get => datos; 
            set
            {
                datos = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Datos"));
            }
        }

        public Visibility esperar;
        public Visibility Esperar
        {
            get => esperar;
            set
            {
                esperar = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Esperar"));
            }
        }

        public Commands.ObtenerAccionesCommand ObtenerAcciones { get; set; }
        public Commands.CrearAccionCommand CrearAccion { get; set; }
        public Commands.GuardarAccionCommand GuardarAccion { get; set; }
        public Commands.GenerateJSONCommand GenerarJSON { get; set; }
    }
}
