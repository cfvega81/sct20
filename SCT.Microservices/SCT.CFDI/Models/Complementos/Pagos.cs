using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos
{
    public class Pagos : PagosAbstract
    {
        [XmlAttribute] public string Version { get { return "1.0"; } set { } }
        [XmlElement] public Pagos_Pago[] Pago { get; set; }
    }
}
