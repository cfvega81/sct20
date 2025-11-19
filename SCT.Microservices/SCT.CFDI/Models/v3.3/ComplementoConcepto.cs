using System.Xml.Serialization;

namespace SCT.CFDI.Models.v3_3;

public class ComplementoConcepto
{
	[XmlArray] public object[] any { get; set; }
}
