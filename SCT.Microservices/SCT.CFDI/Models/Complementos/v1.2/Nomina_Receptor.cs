using System.Xml.Serialization;

namespace SCT.CFDI.Models.Complementos.v1_2
{
    public class Nomina_Receptor
    {
        [XmlAttribute] public string Curp { get; set; }
        [XmlAttribute] public string NumSeguridadSocial { get; set; }
        [XmlAttribute] public string FechaInicioRelLaboral { get; set; }
        [XmlAttribute] public string Antigüedad { get; set; }
        [XmlAttribute] public string TipoContrato { get; set; }
        [XmlAttribute] public string Sindicalizado { get; set; }
        [XmlAttribute] public string TipoJornada { get; set; }
        [XmlAttribute] public string TipoRegimen { get; set; }
        [XmlAttribute] public string NumEmpleado { get; set; }
        [XmlAttribute] public string Departamento { get; set; }
        [XmlAttribute] public string Puesto { get; set; }
        [XmlAttribute] public string RiesgoPuesto { get; set; }
        [XmlAttribute] public string PeriodicidadPago { get; set; }
        [XmlAttribute] public string Banco { get; set; }
        [XmlAttribute] public string CuentaBancaria { get; set; }
        [XmlAttribute] public string SalarioBaseCotApor { get; set; }
        [XmlAttribute] public string SalarioDiarioIntegrado { get; set; }
        [XmlAttribute] public string ClaveEntFed { get; set; }
        [XmlElement] public Nomina_Receptor_SubContratacion[] SubContratacion { get; set; }
    }
}
