using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones
    {
        [XmlAttribute] public string TotalSueldos { get; set; }
        [XmlAttribute] public string TotalSeparacionIndemnizacion { get; set; }
        [XmlAttribute] public string TotalJubilacionPensionRetiro { get; set; }
        [XmlAttribute] public string TotalGravado { get; set; }
        [XmlAttribute] public string TotalExento { get; set; }
        [XmlElement] public Nomina_Percepciones_Percepcion[] Percepcion { get; set; }
        [XmlElement] public Nomina_Percepciones_JubilacionPensionRetiro JubilacionPensionRetiro { get; set; }
        [XmlElement] public Nomina_Percepciones_SeparacionIndemnizacion SeparacionIndemnizacion { get; set; }
    }
}
