using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Emisor_EntidadSNCF
    {
        [XmlAttribute] public string OrigenRecurso { get; set; }
        [XmlAttribute] public string MontoRecursoPropio { get; set; }
    }
}
