using System.Xml.Serialization;
using SCT.CFDI.Models.Complementos;
using SCT.CFDI.Models.Complementos.v2_0;
using SCT.Common.Contracts;

namespace SCT.CFDI.Models.v4_0;

[XmlInclude(typeof(Complementos.v2_0.Pagos))]
[XmlInclude(typeof(CartaPorte))]
public class Complemento_Normal : ComplementosContainerAbstract
{
    [XmlElement(ElementName = "PFintegranteCoordinado", Namespace = "http://www.sat.gob.mx/pfic")]
    public PFIntegranteCoordinado[] PFIntegranteCoordinado { get; set; }
    [XmlElement(ElementName = "Pagos", Namespace = "http://www.sat.gob.mx/Pagos20")] 
    public Complementos.v2_0.Pagos Pagos { get; set; }
    [XmlElement(ElementName = "Nomina", Namespace = "http://www.sat.gob.mx/nomina12", Type = typeof(Complementos.v1_2.Nomina))]
    public Complementos.v1_2.Nomina Nomina { get; set; }

    public override T Instancia<T>()
    {
        return this as T;
    }
}
