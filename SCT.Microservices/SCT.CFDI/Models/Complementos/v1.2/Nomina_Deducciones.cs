using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Deducciones
    {
        [XmlAttribute] public string TotalOtrasDeducciones { get; set; }
        [XmlAttribute] public string TotalImpuestosRetenidos { get; set; }
        [XmlElement] public Nomina_Deducciones_Deduccion[] Deduccion { get; set; }
    }
}
