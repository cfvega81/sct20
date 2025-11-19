using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_Impuestos_Traslados
    {
        [XmlElement] public Pagos_Impuestos_Traslados_Traslado[] Traslado { get; set; }
    }
}
