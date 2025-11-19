using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CausacionIva
{
    public int CausacionIvaid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public string TotTasa15 { get; set; } = null!;

    public string BaseTasa15 { get; set; } = null!;

    public string Ivatasa15 { get; set; } = null!;

    public string TotTasa10 { get; set; } = null!;

    public string BaseTasa10 { get; set; } = null!;

    public string Ivatasa10 { get; set; } = null!;

    public string TotTasa0 { get; set; } = null!;

    public string BaseTasa0 { get; set; } = null!;

    public string TotTasaExento { get; set; } = null!;

    public string BaseTasaExento { get; set; } = null!;

    public string TotOtraTasa { get; set; } = null!;

    public string BaseOtraTasa { get; set; } = null!;

    public string IvaotraTasa { get; set; } = null!;

    public string Isrretenido { get; set; } = null!;

    public string TotOtros { get; set; } = null!;

    public string Ivaretenido { get; set; } = null!;

    public string Captado { get; set; } = null!;

    public string NoCausar { get; set; } = null!;

}
}