using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones_Percepcion_HorasExtra
    {
        [XmlAttribute] public string Dias { get; set; }
        [XmlAttribute] public string TipoHoras { get; set; }
        [XmlAttribute] public string HorasExtra { get; set; }
        [XmlAttribute] public string ImportePagado { get; set; }
    }
}
