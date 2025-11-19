using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones_SeparacionIndemnizacion
    {
        [XmlAttribute] public string TotalPagado { get; set; }
        [XmlAttribute] public string NumAñosServicio { get; set; }
        [XmlAttribute] public string UltimoSueldoMensOrd { get; set; }
        [XmlAttribute] public string IngresoAcumulable { get; set; }
        [XmlAttribute] public string IngresoNoAcumulable { get; set; }
    }
}
