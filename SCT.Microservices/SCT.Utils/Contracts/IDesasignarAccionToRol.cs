using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IDesasignarAccionToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.AccionModel AccionToRemoveSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
