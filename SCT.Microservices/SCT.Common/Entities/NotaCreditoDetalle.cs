using SCT.Common.Models;
using System;

namespace SCT.Common.Entities;

public class NotaCreditoDetalle
{
    public int NotaCreditoDetalleId { get; set; }
    public int NotaCreditoId { get; set; }
    public decimal Importe { get; set; }
    public string Descripcion { get; set; }
    public Estatus Estatus { get; set; }
    public string TokenModificacion { get; set; }
    public int? FechaModificacionId { get; set; }
    public TimeSpan? HoraModificacion { get; set; }

    public NotaCredito NotaCredito { get; set; }
    public Session SesionModificacion { get; set; }
    public DimensionFecha FechaModificacion { get; set; }
}
