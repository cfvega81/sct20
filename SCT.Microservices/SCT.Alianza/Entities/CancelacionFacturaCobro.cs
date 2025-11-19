using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CancelacionFacturaCobro
{
    public int CancelacionFacturaCobroId { get; set; }

    public int FacturaId { get; set; }

    public decimal Cantidad { get; set; }

    public int UsuarioCancelacionId { get; set; }

    public DateTime FechaCancelacion { get; set; }

    public string FacturaPagoJson { get; set; } = null!;

    public string ViajePagoJson { get; set; } = null!;

    public string MotivoCancelacion { get; set; } = null!;

}
}