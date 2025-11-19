using System;

namespace SCT.Common.Entities;

public class ComprobanteLiquidacion
{
    public int ComprobanteLiquidacionId { get; set; }
    public Guid UUID { get; set; }
    public Guid? UUID_Liquidacion { get; set; }
    public int FechaRegistroId { get; set; }
    public TimeSpan HoraRegistro { get; set; }
    public string Token { get; set; }
    public int LiquidacionId { get; set; }

    public Comprobante Comprobante { get; set; }
    public Comprobante CFDI_Liquidacion { get; set; }
    public DimensionFecha FechaRegistro { get; set; }
    public Session Sesion { get; set; }
    public Liquidacion Liquidacion { get; set; }

}

