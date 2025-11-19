using System;
using System.Xml.Serialization;
using SCT.CFDI.Models.Complementos;
using SCT.Common.Contracts;

namespace SCT.CFDI.Models.v4_0;

public class Complemento_CartaPorte3_1 : ComplementosContainerAbstract
{
    [XmlElement(ElementName = "PFintegranteCoordinado", Namespace = "http://www.sat.gob.mx/pfic")]
    public PFIntegranteCoordinado[] PFIntegranteCoordinado { get; set; }

    [XmlElement(ElementName = "Pagos", Namespace = "http://www.sat.gob.mx/Pagos20")] 
    public Complementos.v2_0.Pagos Pagos { get; set; }

    [XmlElement(ElementName = "CartaPorte", Namespace = "http://www.sat.gob.mx/CartaPorte31", Type = typeof(Complementos.v3_1.CartaPorte))] 
    public Complementos.v3_1.CartaPorte CartaPorte { get; set; }

    [XmlElement(ElementName = "Nomina", Namespace = "http://www.sat.gob.mx/nomina12", Type = typeof(Complementos.v1_2.Nomina))]
    public Complementos.v1_2.Nomina Nomina { get; set; }

    public override T Instancia<T>()
    {
        return this as T;
    }
}
