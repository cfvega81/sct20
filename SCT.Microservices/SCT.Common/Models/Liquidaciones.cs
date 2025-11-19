using SCT.Common.Models;
using System;

public class ObtenerLiquidacionPorGenerarModel
{
    public Guid UUID { get; set; }
    public string Version { get; set; }
    public int ComprobantePagoId { get; set; }
	public decimal TotalComprobante { get; set; }
    public string ReferenciaPago { get; set; }
    public int Parcialidad{ get; set; }
    public decimal TotalPago { get; set; }
    public decimal PorcentajePagado { get; set; }
    public int ComprobanteViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int ClienteId { get; set; }
    public int SocioId { get; set; }
    public int PermisoId { get; set; }
    public string ReferenciaViaje { get; set; }
    public decimal TotalViaje { get; set; }
    public float PorcentajeViaje { get; set; }
    public decimal TotalAPagar_1 { get; set; }
    public decimal TotalAPagar_2 { get; set; }

}

public class ObtenerPagoComprobanteModel
{
    public long Indice { get; set; }
    public Guid UUID { get; set; }
    public string Version { get; set; }
    public string Folio { get; set; }
    public string Serie { get; set; }
    public int ComprobantePagoId { get; set; }
    public decimal TotalComprobante { get; set; }
    public int FechaPagoId { get; set; }
    public DateTime FechaPago { get; set; }
    public int ClienteId { get; set; }
    public int SocioId { get; set; }
    public int PermisoId { get; set; }
    public string ReferenciaPago { get; set; }
    public int Parcialidad { get; set; }
    public decimal ImportePago { get; set; }
    public decimal TrasladosPago { get; set; }
    public decimal RetencionesPago { get; set; }
    public decimal TotalPago { get; set; }
    public decimal PorcentajePagado { get; set; }
    public string FolioContrarecibo { get; set; }
    public int ComprobanteViajeId { get; set; }
    public int ContrareciboViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public string ReferenciaViaje { get; set; }
    public decimal ImporteViaje { get; set; }
    public decimal TrasladosViaje { get; set; }
    public decimal RetencionesViaje { get; set; }
    public decimal TotalViaje { get; set; }
    public decimal PorcentajeViaje { get; set; }
    //public decimal PorcentajeReal { get; set; }
    public ComprobanteEstatus EstatusComprobante { get; set; }
    public ComprobantePagoEstatus EstatusPago { get; set; }
    public Estatus EstatusContrarecibo { get; set; }
    public Estatus EstatusViaje { get; set; }
}

public class ObtenerParticipacionViajeModel
{
    public Guid UUID { get; set; }
    public string Version { get; set; }
    public int ComprobanteViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int ClienteId { get; set; }
    public int SocioId { get; set; }
    public int PermisoId { get; set; }
    public int CamionId { get; set; }
    public string Referencia { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }
    public decimal PorcentajeParticipacion { get; set; }
    public ComprobanteEstatus EstatusComprobante { get; set; }
    public Estatus EstatusContrarecibo { get; set; }
    public Estatus EstatusViaje { get; set; }
}

public class BuscarLiquidacionModel
{
    public string LiquidacionFolio { get; set; }
    public string ComprobanteFolio { get; set; }
    public string PagoFolio { get; set; }
    public string ContrareciboFolio { get; set; }
    public string Referencia { get; set; }
    public string Cliente { get; set; }
    public string Socio { get; set; }
    public DateTime FechaPago { get; set; }
    public int LiquidacionId { get; set; }
    public int LiquidacionComprobanteDetalleId { get; set; }
    public int ClienteId { get; set; }
    public int SocioId { get; set; }
    public int FechaPagoId { get; set; }
    public int ContrareciboViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public Guid Uuid_Comprobante { get; set; }
    public Guid Uuid_Pago { get; set; }
}

public class ProcesoLiquidacionModel
{
    public int socio { get; set; }
    public int viaje { get; set; }
    public Guid uuid { get; set; }
    public int pago_id { get; set; }
    public decimal fact_sub_total { get; set; }
    public decimal fact_tasladados { get; set; }
    public decimal fact_retenidos { get; set; }
    public decimal fact_total { get; set; }
    public decimal nc_sub_total { get; set; }
    public decimal nc_tasladados { get; set; }
    public decimal nc_retenidos { get; set; }
    public decimal nc_total { get; set; }
    public decimal pago_sub_total { get; set; }
    public decimal pago_tasladados { get; set; }
    public decimal pago_retenidos { get; set; }
    public decimal pago_total { get; set; }
    public decimal viaje_sub_total { get; set; }
    public decimal viaje_tasladados { get; set; }
    public decimal viaje_retenidos { get; set; }
    public decimal viaje_total { get; set; }
    public decimal viaje_porc { get; set; }
    public decimal nc_por_aplicar { get; set; }
    public decimal parte_sub_total { get; set; }
    public decimal parte_tasladados { get; set; }
    public decimal parte_retenidos { get; set; }
    public decimal parte_total { get; set; }
    public decimal n_c_real { get; set; }
    public decimal a_pagar { get; set; }
    public decimal pendiente { get; set; }
    public decimal a_pagar_real { get; set; }
    public decimal porc_a_pagar_real { get; set; }
    public decimal porc_n_c { get; set; }
}
