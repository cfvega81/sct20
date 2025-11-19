using System.ComponentModel.DataAnnotations;

namespace SCT.Common.Models;

[ValidarTipoCartaPorte]
public class GenerarCartaPorteModel
{
    [Range(1, int.MaxValue)]
    public int ClienteId { get; set; }
    public TipoGeneracionCartaPorte TipoGeneracion { get; set; }
    public TipoCardinalidadCartaPorte Cardinalidad { get; set; }

    public DatosComprobante DatosComprobante { get; set; }
    public DatosCartaPorte DatosCartaPorte { get; set; }

    public decimal PrecioPorUnidad { get; set; }
    public bool CalcularRetencion { get; set; }

    public DatosCartaPorteViaje[] Viajes { get; set; }
}

public class DatosCartaPorteViaje
{
    #region Con Viaje
    /// <summary>
    /// En realidad es el identificador del viaje detalle 
    /// </summary>
    public int ViajeId { get; set; }
    #endregion

    #region Sin viaje
    public int SocioId { get; set; }
    public int CamionId { get; set; }
    #endregion

    public string Referencia { get; set; }

    public DatoCartaPorteMercancia Mercancias { get; set; }
    public DatoCartaPorteAutotransporte Autotransporte { get; set; }
    public DatoCartaPorteFiguraTransporte[] FigurasTransporte { get; set; }
}
