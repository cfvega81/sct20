using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IRuta
    {
        Models.RutaModel ModelSelected { get; set; }
        System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> Datos { get; set; }
        Visibility Esperar { get; set; }
    }
}
