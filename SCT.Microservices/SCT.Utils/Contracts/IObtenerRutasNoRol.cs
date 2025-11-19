using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerRutasNoRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> RutasNoRol { get; set; }
        Visibility Esperar { get; set; }
    }
}
