using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class InformacionAduanera
{
    [XmlAttribute] public string NumeroPedimento { get; set; }
}
