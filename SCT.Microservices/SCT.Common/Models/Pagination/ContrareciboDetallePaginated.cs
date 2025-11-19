namespace SCT.Common.Models.Pagination;

public class ContrareciboDetallePaginated
{
    public int ContrareciboViajeId { get; set; }
    public int ContrareciboViajeDetalleId { get; set; }
    public int ClienteId { get; set; }
    public int SocioId { get; set; }
    public string Folio { get; set; }
    public string Referencia { get; set; }
    public string Descripcion { get; set; }
    public decimal Cantidad { get; set; }
    public decimal PrecioUnidad { get; set; }
    public decimal ImpuestosTrasladados { get; set; }
    public decimal ImpuestosRetenidos { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Total { get; set; }
    public short Estatus { get; set; }
}
