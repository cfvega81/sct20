using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerRutasPorRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> RutasRol { get; set; }
        Visibility Esperar { get; set; }
    }
}
