using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos_Impuestos_Retenciones
    {
        [XmlElement] public Pagos_Impuestos_Retenciones_Retencion[] Retencion { get; set; }
    }
}
