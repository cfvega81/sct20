using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Emisor
    {
        [XmlAttribute] public string Curp { get; set; }
        [XmlAttribute] public string RegistroPatronal { get; set; }
        [XmlAttribute] public string RfcPatronOrigen { get; set; }
        [XmlElement] public Nomina_Emisor_EntidadSNCF EntidadSNCF { get; set; }
    }
}
