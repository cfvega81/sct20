using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IDesasignarRutaToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.RutaModel RutaToRemoveSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
