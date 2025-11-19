using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class RelacionFpNc
{
    public int FacturaPagoId { get; set; }

    public int? NotaCreditoId { get; set; }

    public string? NotaCreditoFolio { get; set; }
}
}