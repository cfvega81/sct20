using System;

namespace SCT.Common.Models;

public class BuscarComprobanteResponse
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public string Folio { get; set; }
    public BuscarComprobanteTipo Tipo { get; set; }
    public string RazonSocial { get; set; }
    public DateTime Fecha { get; set; }
    public string Notas { get; set; }
    public decimal SubTotal { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal Total { get; set; }
    public decimal Pagado { get; set; }
    public decimal PorPagar { get; set; }

    public override int GetHashCode()
    {
        return Uuid.GetHashCode();
    }

    public override bool Equals(object obj)
    {
        BuscarComprobanteResponse val = obj as BuscarComprobanteResponse;
        if (obj == null)
        {
            return false;
        }
        return val.Uuid == Uuid;
    }
}

public class BuscarNCResponse
{
    public int notaCreditoId { get; set; }
    public Guid uuid { get; set; }
    public string folio { get; set; }
    public string folioComprobante { get; set; }
    public DateTime fecha { get; set; }
    public string razonSocial { get; set; }
    public decimal total { get; set; }
    public decimal pendiente { get; set; }
    public Estatus estatus { get; set; }
}
