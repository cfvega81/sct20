using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace SCT.Utils.Contracts
{
    public interface IAsignarRutaToRol
    {
        Models.RolModel RolSelected { get; set; }
        Models.RutaModel RutaSelected { get; set; }
        Visibility Esperar { get; set; }
    }
}
