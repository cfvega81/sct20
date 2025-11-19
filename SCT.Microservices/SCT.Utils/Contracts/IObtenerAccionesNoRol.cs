using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerAccionesNoRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.AccionModel> AccionesNoRol { get; set; }
        Visibility Esperar { get; set; }
    }

}
