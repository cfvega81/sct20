using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerAcciones
    {
        System.Collections.ObjectModel.ObservableCollection<Models.AccionModel> Datos { get; set; }
        public Visibility Esperar { get; set; }
    }
}
