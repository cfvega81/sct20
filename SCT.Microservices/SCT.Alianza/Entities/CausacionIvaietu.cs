using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CausacionIvaietu
{
    public int CausacionIvaietuid { get; set; }

    public int PolizaId { get; set; }

    public string Identificador { get; set; } = null!;

    public string Ivatasa15NoAcred { get; set; } = null!;

    public string Ivatasa10NoAcred { get; set; } = null!;

    public string Ietu { get; set; } = null!;

    public string Modificado { get; set; } = null!;

    public string Origen { get; set; } = null!;

    public string TotTasa16 { get; set; } = null!;

    public string BaseTasa16 { get; set; } = null!;

    public string Ivatasa16 { get; set; } = null!;

    public string Ivatasa16NoAcred { get; set; } = null!;

    public string TotTasa11 { get; set; } = null!;

    public string BaseTasa11 { get; set; } = null!;

    public string Ivatasa11 { get; set; } = null!;

    public string Ivatasa11NoAcred { get; set; } = null!;

}
}