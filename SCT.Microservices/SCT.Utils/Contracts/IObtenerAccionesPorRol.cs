using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerAccionesPorRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.AccionModel> AccionesRol { get; set; }
        Visibility Esperar { get; set; }
    }
}
