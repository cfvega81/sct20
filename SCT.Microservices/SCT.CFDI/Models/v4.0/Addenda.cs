using System.Xml.Serialization;

namespace SCT.CFDI.Models.v4_0;

public class Addenda
{
    [XmlArray] public object[] any { get; set; }
}
