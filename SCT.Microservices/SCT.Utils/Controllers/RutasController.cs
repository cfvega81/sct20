using SCT.Utils.Contracts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;

namespace SCT.Utils.Controllers
{
    public class RutasController : INotifyPropertyChanged, IObtenerRutas, IRuta, IDisposable
    {
        public RutasController()
        {
            ObtenerRutas = new Commands.ObtenerRutasCommand();
            CrearRuta = new Commands.CrearRutaCommand();
            GuardarRuta = new Commands.GuardarRutaCommand();
            GenerarJSON = new Commands.GenerateJSONCommand();
            GenerarJSON.CanExecute(this);
        }

        public void Dispose()
        {
            if (modelSelected != null) modelSelected.PropertyChanged -= ModelSelected_PropertyChanged;
            ObtenerRutas = null;
            CrearRuta = null;
            GuardarRuta = null;
            GenerarJSON = null;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private Models.RutaModel modelSelected;
        public Models.RutaModel ModelSelected
        {
            get { return modelSelected; }
            set
            {
                if (modelSelected != null) modelSelected.PropertyChanged -= ModelSelected_PropertyChanged;
                modelSelected = value;
                if (modelSelected != null) modelSelected.PropertyChanged += ModelSelected_PropertyChanged;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ModelSelected"));
                GuardarRuta.CanExecute(this);
            }
        }

        private void ModelSelected_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            GuardarRuta.CanExecute(this);
        }

        private System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> datos;
        public System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> Datos
        {
            get { return datos; }
            set
            {
                datos = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Datos"));
            }
        }

        public Commands.ObtenerRutasCommand ObtenerRutas { get; set; }
        public Commands.CrearRutaCommand CrearRuta { get; set; }
        public Commands.GuardarRutaCommand GuardarRuta { get; set; }
        public Commands.GenerateJSONCommand GenerarJSON { get; set; }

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
    }
}
