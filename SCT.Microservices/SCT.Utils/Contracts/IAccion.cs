using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IAccion
    {
        Models.AccionModel ModelSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
