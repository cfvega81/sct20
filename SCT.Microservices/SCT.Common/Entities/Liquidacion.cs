using SCT.Common.Models;
using System;
using System.Collections.Generic;

namespace SCT.Common.Entities;

public class Liquidacion
{
    public int LiquidacionId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
    public int SocioId { get; set; }
    public int FechaGeneracionId { get; set; }
    public int FechaRegistroId { get; set; }
    public TimeSpan HoraRegistro { get; set; }
    public decimal Total { get; set; }
    public Estatus Estatus { get; set; }
    public RespuestaSiNo EstaImpresa { get; set; }
    public string Token { get; set; }

    public LiquidacionDatos Datos { get; set; }
    public List<LiquidacionComprobante> Comprobantes { get; set; }
    public LiquidacionPoliza Poliza { get; set; }
}
public class LiquidacionDatos
{
    public int LiquidacionDatosId { get; set; }
    public int LiquidacionId { get; set; }
    public string RazonSocial { get; set; }
    public string Calle { get; set; }
    public string NoExterior { get; set; }
    public string NoInterior { get; set; }
    public string Cp { get; set; }
    public string Colonia { get; set; }
    public string Localidad { get; set; }
    public string Ciudad { get; set; }
    public string Estado { get; set; }
    public string Pais { get; set; }
    public string Rfc { get; set; }

    public Liquidacion Liquidacion { get; set; }
}
public class LiquidacionComprobante
{
    public int LiquidacionComprobanteId { get; set; }
    public int LiquidacionId { get; set; }
    public Guid Uuid { get; set; }
    public int NoViajes { get; set; }
    public string Folio { get; set; }
    public string Serie { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }
    public decimal PorcentajePagado { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public List<LiquidacionDeduccion> Deducciones { get; set; }
    public List<LiquidacionImpuesto> Impuestos { get; set; }
    public List<LiquidacionComprobanteDetalle> Detalle { get; set; }
}
public class LiquidacionDeduccion 
{
    public int LiquidacionDeduccionId { get; set; }
    public int LiquidacionComprobanteId { get; set; }
    public int LiquidacionId { get; set; }
    public string Descripcion { get; set; }
    public decimal Importe { get; set; }
    public int ComprobantePagoId { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public LiquidacionComprobante LiquidacionComprobante { get; set; }
    public List<LiquidacionNotaCredito> LiquidacionesNotaCredito { get; set; }
}
public class LiquidacionImpuesto 
{
    public int LiquidacionImpuestoId { get; set; }
    public int LiquidacionComprobanteId { get; set; }
    public int LiquidacionId { get; set; }
    public decimal TasaOCuota { get; set; }
    public string Impuesto { get; set; }
    public string TipoImpuesto { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public LiquidacionComprobante LiquidacionComprobante { get; set; }
}

public class LiquidacionPoliza 
{
    public int LiquidacionPolizaId { get; set; }
    public int LiquidacionId { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
    public int BancoId { get; set; }
    public string Banco { get; set; }
    public string RazonSocial { get; set; }
    public string Referencia { get; set; }
    public int FechaGeneracionId { get; set; }
    public int? FechaEntregaId { get; set; }
    public TimeSpan? HoraEntrega { get; set; }
	public decimal Total { get; set; }
	public string TotalLetra { get; set; }
    public LiquidacionPolizaTipo TipoPoliza { get; set; }
    public LiquidacionChequeEstatus Estatus { get; set; }
    public RespuestaSiNo EstaImpreso { get; set; }

    public DateTime CreatedOn { get; set; }
    public DateTime? LastUpdateOn { get; set; }
    public string TokenCreate { get; set; }
    public string LastTokenUpdate { get; set; }
    public Session Creator { get; set; }
    public Session LastUpdater { get; set; }

    public Liquidacion Liquidacion { get; set; }
}
public class LiquidacionPagada 
{
    public int LiquidacionPagadaId { get; set; }
    public int LiquidacionComprobanteId { get; set; }
    public int LiquidacionId { get; set; }
    public int LiquidacionPolizaId { get; set; }
    public int FechaPagoId { get; set; }
    public TimeSpan HoraPago{ get; set; }
    public Estatus Estatus { get; set; }

    public DateTime CreatedOn { get; set; }
    public DateTime? LastUpdateOn { get; set; }
    public string TokenCreate { get; set; }
    public string LastTokenUpdate { get; set; }
    public Session Creator { get; set; }
    public Session LastUpdater { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public LiquidacionComprobante LiquidacionComprobante { get; set; }
    public LiquidacionPoliza Poliza { get; set; }
}
public class LiquidacionCancelada
{
    public int LiquidacionCanceladaId { get; set; }
    public int LiquidacionId { get; set; }
    public int FechaCancelacionId { get; set; }
    public TimeSpan HoraCancelacion { get; set; }
    public string Motivo { get; set; }
    public string Token { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public DimensionFecha FechaCancelacion { get; set; }
    public Session Sesion { get; set; }
}
public class LiquidacionComprobanteDetalle
{
    public int LiquidacionComprobanteDetalleId { get; set; }
    public int LiquidacionId { get; set; }
    public int LiquidacionComprobanteId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int ComprobantePagoId { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public LiquidacionComprobante LiquidacionComprobante { get; set; }
    public ContrareciboViajeDetalle ContrareciboViajeDetalle { get; set; }
}

public class LiquidacionNotaCredito
{
    public int LiquidacionNotaCreditoId { get; set; }
    public int LiquidacionId { get; set; }
    public int LiquidacionComprobanteId { get; set; }
    public int LiquidacionDeduccionId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int RelacionViajeNotaCreditoId { get; set; }
    public decimal Importe { get; set; }
    public bool Estatus { get; set; }

    public Liquidacion Liquidacion { get; set; }
    public LiquidacionComprobante LiquidacionComprobante {get;set;} 
    public LiquidacionDeduccion LiquidacionDeduccion {get;set;} 
    public ContrareciboViajeDetalle ContrareciboViajeDetalle {get;set;} 
    public RelacionViajesNotasCredito RelacionViajesNotaCredito {get;set;} 


}
