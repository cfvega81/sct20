using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones_Percepcion
    {
        [XmlAttribute] public string TipoPercepcion { get; set; }
        [XmlAttribute] public string Clave { get; set; }
        [XmlAttribute] public string Concepto { get; set; }
        [XmlAttribute] public string ImporteGravado { get; set; }
        [XmlAttribute] public string ImporteExento { get; set; }
        [XmlElement] public Nomina_Percepciones_Percepcion_AccionesOTitulos AccionesOTitulos { get; set; }
        [XmlElement] public Nomina_Percepciones_Percepcion_HorasExtra[] HorasExtra { get; set; }
    }
}
