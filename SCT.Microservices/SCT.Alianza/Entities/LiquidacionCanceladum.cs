using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class LiquidacionCanceladum
{
    public int LiquidacionCanceladaId { get; set; }

    public int LiquidacionId { get; set; }

    public int ChequeId { get; set; }

    public int FacturaId { get; set; }

    public long Fecha { get; set; }

    public string Usuario { get; set; } = null!;

    public string Motivo { get; set; } = null!;

}
}