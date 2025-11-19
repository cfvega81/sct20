using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_Impuestos_Retenciones_Retencion
    {
        [XmlAttribute] public string Impuesto { get; set; }
        [XmlAttribute] public string Importe { get; set; }
    }
}
