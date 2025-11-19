using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IObtenerRutas
    {
        System.Collections.ObjectModel.ObservableCollection<Models.RutaModel> Datos { get; set; }
        Visibility Esperar { get; set; }
    }

}
