using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Incapacidades_Incapacidad
    {
        [XmlAttribute] public string DiasIncapacidad { get; set; }
        [XmlAttribute] public string TipoIncapacidad { get; set; }
        [XmlAttribute] public string ImporteMonetario { get; set; }
    }
}
