using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones_JubilacionPensionRetiro
    {
        [XmlAttribute] public string TotalUnaExhibicion { get; set; }
        [XmlAttribute] public string TotalParcialidad { get; set; }
        [XmlAttribute] public string MontoDiario { get; set; }
        [XmlAttribute] public string IngresoAcumulable { get; set; }
        [XmlAttribute] public string IngresoNoAcumulable { get; set; }
    }
}
