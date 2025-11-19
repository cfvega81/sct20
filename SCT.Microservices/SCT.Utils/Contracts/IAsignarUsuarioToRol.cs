using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IAsignarUsuarioToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.UsuarioModel UsuarioSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
