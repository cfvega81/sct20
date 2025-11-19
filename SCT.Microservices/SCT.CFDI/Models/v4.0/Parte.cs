using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Parte
{
    [XmlAttribute] public string ClaveProdServ { get; set; }
    [XmlAttribute] public string NoIdentificacion { get; set; }
    [XmlAttribute] public string Cantidad { get; set; }
    [XmlAttribute] public string Unidad { get; set; }
    [XmlAttribute] public string Descripcion { get; set; }
    [XmlAttribute] public string ValorUnitario { get; set; }
    [XmlAttribute] public string Importe { get; set; }

    [XmlElement] public InformacionAduanera[] InformacionAduanera { get; set; }
}
