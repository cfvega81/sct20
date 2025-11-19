using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina
    {
        [XmlAttribute] public string Version { get { return "1.2"; } set { } }
        [XmlAttribute] public string TipoNomina { get { return "E"; } set { } }
        [XmlAttribute] public string FechaPago { get; set; }
        [XmlAttribute] public string FechaInicialPago { get; set; }
        [XmlAttribute] public string FechaFinalPago { get; set; }
        [XmlAttribute] public string NumDiasPagados { get; set; }
        [XmlAttribute] public string TotalPercepciones { get; set; }
        [XmlAttribute] public string TotalDeducciones { get; set; }
        [XmlAttribute] public string TotalOtrosPagos { get; set; }
        [XmlElement] public Nomina_Emisor Emisor { get; set; }
        [XmlElement] public Nomina_Receptor Receptor { get; set; }
        [XmlElement] public Nomina_Percepciones Percepciones { get; set; }
        [XmlElement] public Nomina_Deducciones Deducciones { get; set; }
        [XmlElement] public Nomina_OtrosPagos OtrosPagos { get; set; }
        [XmlElement] public Nomina_Incapacidades Incapacidades { get; set; }
    }
}
