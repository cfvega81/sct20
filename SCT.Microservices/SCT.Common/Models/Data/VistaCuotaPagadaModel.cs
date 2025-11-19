using SCT.Common.Entities;
using System;

namespace SCT.Common.Models.Data;

public class VistaCuotaPagadaModel
{
    public int CuotaPagadaId { get; set; }
    public int CuotaId { get; set; }
    public int FechaPagoId { get; set; }
    public TimeSpan HoraPago { get; set; }
    public decimal Importe { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public CuotaPagadaEstatus Estatus { get; set; }
    public string Token { get; set; }
    public string TokenAutorizacion { get; set; }
    public long? CajaId { get; set; }
    public Guid IdPago { get; set; }
    public int Folio { get; set; }
    public string Serie { get; set; }
}
