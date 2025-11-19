using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerUsuariosNoRol
    {
        public Models.RolModel RolSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.UsuarioModel> UsuariosNoRol { get; set; }
        Visibility Esperar { get; set; }
    }
}
