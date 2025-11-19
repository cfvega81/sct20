namespace SCT.Common.Models;

public class DatosCartaPorte
{
    public DatoCartaPorteUbicacion[] Ubicaciones { get; set; }
    public DatoCartaPorteMercancia[] Mercancias { get; set; }
    public DatoCartaPorteAutotransporte Autotransporte { get; set; }
    public DatoCartaPorteFiguraTransporte[] FigurasTransporte { get; set; }
}
