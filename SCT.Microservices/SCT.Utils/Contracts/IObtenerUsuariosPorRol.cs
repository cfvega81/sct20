using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerUsuariosPorRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.UsuarioModel> UsuariosRol { get; set; }
        Visibility Esperar { get; set; }
    }
}
