using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IDesasignarUsuarioToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.UsuarioModel UsuarioToRemoveSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
