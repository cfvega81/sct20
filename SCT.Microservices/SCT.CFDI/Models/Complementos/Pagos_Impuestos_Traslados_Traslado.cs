using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_Impuestos_Traslados_Traslado
    {
        [XmlAttribute] public string Impuesto { get; set; }
        [XmlAttribute] public string TipoFactor { get; set; }
        [XmlAttribute] public string TasaOCuota { get; set; }
        [XmlAttribute] public string Importe { get; set; }
    }
}
