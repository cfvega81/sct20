namespace SCT.Common.Models;

public class DatoCartaPorteMercancia
{
    public string ProductoCode { get; set; }
    public string Descripcion { get; set; }
    public decimal Cantidad { get; set; }
    public string UnidadCode { get; set; }
    public decimal PesoKG { get; set; }
    public DatoCartaPorteMercanciaTransportada[] Transportadas { get; set; }
}
