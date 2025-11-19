using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IAsignarAccionToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.AccionModel AccionSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
