using System;

namespace SCT.Common.Models;

public class DatoCartaPorteUbicacion
{
    public string Tipo { get; set; }
    public string Code { get; set; }
    public string Rfc { get; set; }
    public decimal Distancia { get; set; }
    public DateTime FechaHora { get; set; }
    public string PaisCode { get; set; }
    public string CodigoPostal { get; set; }
    public string EstadoCode { get; set; }
    public string MunicipioCode { get; set; }
    public string LocalidadCode { get; set; }
    public string Version { get; set; }
}
