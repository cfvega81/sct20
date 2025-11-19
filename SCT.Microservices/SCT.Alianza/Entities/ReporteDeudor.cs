using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class ReporteDeudor
{
    public int ReporteDeudorId { get; set; }

    public DateTime Fecha { get; set; }

    public bool Impreso { get; set; }

}
}