using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v2_0
{
    public class Pagos : PagosAbstract
    {
        [XmlAttribute] public string Version { get { return "2.0"; } set { } }
        [XmlElement] public Pagos_Totales Totales { get; set; }
        [XmlElement] public Pagos_Pago[] Pago { get; set; }
    }
}
