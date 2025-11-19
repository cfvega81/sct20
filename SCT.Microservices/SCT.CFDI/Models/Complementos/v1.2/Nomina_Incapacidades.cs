using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Incapacidades
    {
        [XmlElement] public Nomina_Incapacidades_Incapacidad[] Incapacidad { get; set; }
    }
}
