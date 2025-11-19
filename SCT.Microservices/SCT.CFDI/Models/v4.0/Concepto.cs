using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Concepto
{
    [XmlAttribute] public string ClaveProdServ { get; set; }
    [XmlAttribute] public string NoIdentificacion { get; set; }
    [XmlAttribute] public string Cantidad { get; set; }
    [XmlAttribute] public string ClaveUnidad { get; set; }
    [XmlAttribute] public string Unidad { get; set; }
    [XmlAttribute] public string Descripcion { get; set; }
    [XmlAttribute] public string ValorUnitario { get; set; }
    [XmlAttribute] public string Importe { get; set; }
    [XmlAttribute] public string Descuento { get; set; }
    [XmlAttribute] public string ObjetoImp { get; set; }

    [XmlElement] public ConceptoImpuestos Impuestos { get; set; }
    [XmlElement] public ACuentaTerceros ACuentaTerceros { get; set; }
    [XmlElement] public InformacionAduanera[] InformacionAduanera { get; set; }
    [XmlElement] public CuentaPredial[] CuentaPredial { get; set; }
    [XmlElement] public ComplementoConcepto ComplementoConcepto { get; set; }
    [XmlElement] public Parte[] Parte { get; set; }
}
