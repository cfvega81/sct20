using SCT.Common.Entities;
using System;
using System.Collections.Generic;

namespace SCT.Common.Models;

public class ObtenerConciliacionViajeModel
{
    public int ContrareciboViajeId { get; set; }
    public int FolioViaje { get; set; }
    public string SerieViaje { get; set; }
    public Estatus EstatusViaje { get; set; }
    public Guid Uuid { get; set; }
    public string FolioFactura { get; set; }
    public string SerieFactura { get; set; }
    public ComprobanteEstatus EstatusFactura { get; set; }
    public int LiquidacionId { get; set; }
    public int FolioLiquidacion { get; set; }
    public string SerieLiquidacion { get; set; }
    public Estatus EstatusLiquidacion { get; set; }
}

public class ConciliacionViajeRequest
{
    public TipoConciliacion Tipo { get; set; }
    public int? Folio { get; set; }
    public int? Id { get; set; }
}

public class ConciliacionViajeResponse
{
    public ContrareciboViaje ContrareciboViaje { get; set; }
    public List<Comprobante>  Facturas { get; set; }
    public List<Liquidacion> Liquidaciones { get; set; }
}

public class ConciliacionFacturaResponse
{
    public Comprobante Factura { get; set; }
    public List<ContrareciboViaje> ContrarecibosViaje { get; set; }
    public List<Liquidacion> Liquidaciones { get; set; }
}

public class ConciliacionLiquidacionResponse
{
    public Liquidacion Liquidacion { get; set; }
    public List<Comprobante>  Facturas { get; set; }
    public List<ContrareciboViaje> ContrarecibosViaje { get; set; }
}


public enum TipoConciliacion
{
    Viaje = 1,
    Factura = 2,
    Liquidacion = 3
}
