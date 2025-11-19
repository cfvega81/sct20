using System.Xml.Serialization;
using SCT.CFDI.Models.Complementos;

namespace SCT.CFDI.Models.v3_3;

public class Complemento
{
	[XmlElement(ElementName = "PFintegranteCoordinado", Namespace = "http://www.sat.gob.mx/pfic")] public PFIntegranteCoordinado[] PFIntegranteCoordinado { get; set; }
    [XmlElement(ElementName = "Pagos", Namespace = "http://www.sat.gob.mx/Pagos")] public Pagos Pagos { get; set; }
}
