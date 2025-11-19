using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class Addenda
{
    [XmlArray] public object[] any { get; set; }
}
