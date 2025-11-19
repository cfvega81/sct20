using SCT.Common.Entities;
using System;

namespace SCT.Common.Models
{
    public class ObtenerPagosComprobanteResponse
    {
        public ObtenerPagosComprobanteResponse()
        {
        }

        public Guid UUID { get; set; }
        public string Folio { get; set; }
        public DateTime Fecha { get; set; }
        public string Receptor { get; set; }
        public decimal SubTotal { get; set; }
        public decimal ImpuestosRetenidos { get; set; }
        public decimal ImpuestosTrasladados { get; set; }
        public decimal Total { get; set; }

        public ObtenerPagosComprobanteDetalleResponse[] Pagos { get; set; }
    }

    public class ObtenerPagosComprobanteDetalleResponse
    {
        public Guid UUID { get; set; }
        public Guid UUIDComprobante { get; set; }
        public string FolioPago { get; set; }
        public string SeriePago { get; set; }
        public DateTime Fecha { get; set; }
        public int Parcialidad { get; set; }
        public string Referencia { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Retenciones { get; set; }
        public decimal Traslados { get; set; }
        public decimal Total { get; set; }
        public CancelarComprobanteDetalleModel Comprobante { get; set; }
    }
}

public class PagosComprobanteModel
{
    public Guid UUID { get; set; }
    public string FolioPago { get; set; }
    public string SeriePago { get; set; }
    public string Folio { get; set; }
    public DateTime Fecha { get; set; }
    public string Receptor { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal Total { get; set; }
    public Guid UUIDPago { get; set; }
    public DateTime FechaPago { get; set; }
    public int Parcialidad { get; set; }
    public string Referencia { get; set; }
}
