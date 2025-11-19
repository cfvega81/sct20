using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Receptor_SubContratacion
    {
        [XmlAttribute] public string RfcLabora { get; set; }
        [XmlAttribute] public string PorcentajeTiempo { get; set; }
    }
}
