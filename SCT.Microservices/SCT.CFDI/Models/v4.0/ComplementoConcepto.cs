using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class ComplementoConcepto
{
    [XmlArray] public object[] any { get; set; }
}
