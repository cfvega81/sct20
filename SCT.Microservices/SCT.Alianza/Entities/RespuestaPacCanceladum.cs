using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class RespuestaPacCanceladum
{
    public int Id { get; set; }

    public int RespuestaPacid { get; set; }

    public int? FacturaId { get; set; }

    public DateTime Fecha { get; set; }

    public string Respuesta { get; set; } = null!;

    public int? NotaCreditoId { get; set; }

    public int? FacturaPagoId { get; set; }
}
}