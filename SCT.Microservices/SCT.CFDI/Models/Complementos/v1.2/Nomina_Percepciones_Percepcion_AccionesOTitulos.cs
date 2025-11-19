using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Percepciones_Percepcion_AccionesOTitulos
    {
        [XmlAttribute] public string ValorMercado { get; set; }
        [XmlAttribute] public string PrecioAlOtorgarse { get; set; }
    }
}
