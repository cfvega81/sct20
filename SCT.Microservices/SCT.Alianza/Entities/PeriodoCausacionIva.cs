using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class PeriodoCausacionIva
{
    public int PeriodoCausacionIvaid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string EjercicioAsignado { get; set; } = null!;

    public string PeriodoAsignado { get; set; } = null!;

}
}