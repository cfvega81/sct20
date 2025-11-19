using System.Collections.Generic;
using System.Xml.Serialization;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Operations;

namespace SCT.CFDI.Models.v3_3;

[XmlRoot("Comprobante", Namespace = "http://www.sat.gob.mx/cfd/3")]
public class Comprobante : ComprobanteAbstract
{
    #region Atributos
    [XmlAttribute] public string Version { get { return "3.3"; } set { } }
    [XmlAttribute] public string Serie { get; set; }
    [XmlAttribute] public string Folio { get; set; }
    [XmlAttribute] public string Fecha { get; set; }
    [XmlAttribute] public string Sello { get; set; }
    [XmlAttribute] public string FormaPago { get; set; }
    [XmlAttribute] public string NoCertificado { get; set; }
    [XmlAttribute] public string Certificado { get; set; }
    [XmlAttribute] public string CondicionesDePago { get; set; }
    [XmlAttribute] public string SubTotal { get; set; }
    [XmlAttribute] public string Descuento { get; set; }
    [XmlAttribute] public string Moneda { get; set; }
    [XmlAttribute] public string TipoCambio { get; set; }
    [XmlAttribute] public string Total { get; set; }
    [XmlAttribute] public string TipoDeComprobante { get; set; }
    [XmlAttribute] public string MetodoPago { get; set; }
    [XmlAttribute] public string LugarExpedicion { get; set; }
    [XmlAttribute] public string Confirmacion { get; set; }
    #endregion

    #region Elementos
    [XmlElement] public CfdiRelacionados CfdiRelacionados { get; set; }
    [XmlElement] public Emisor Emisor { get; set; }
    [XmlElement] public Receptor Receptor { get; set; }
    [XmlElement] public Conceptos Conceptos { get; set; }
    [XmlElement] public Impuestos Impuestos { get; set; }
    [XmlElement] public Complemento Complemento { get; set; }
    [XmlElement] public Addenda Addenda { get; set; }
    #endregion

    #region Ignorados
    [XmlIgnore] public ResultadoTimbrado Resultado { get; set; }
    [XmlIgnore] public List<ComprobanteCuota> Cuotas { get; set; }
    [XmlIgnore] public List<ComprobanteLiquidacion> Liquidaciones { get; set; }
    [XmlIgnore] public List<ComprobanteViaje> Viajes { get; set; }
    [XmlIgnore] public List<ComprobantePago> Pagos { get; set; }
    [XmlIgnore] public List<ComprobanteImpuesto> ComprobanteImpuestos { get; set; }
    [XmlIgnore] public CalcularContrareciboViajeModel Saldo { get; set; }
    #endregion

    public Comprobante()
    {
        Cuotas = new List<ComprobanteCuota>();
        Pagos = new List<ComprobantePago>();
        Viajes = new List<ComprobanteViaje>();
        Saldo = new CalcularContrareciboViajeModel();
        Liquidaciones = new List<ComprobanteLiquidacion>();
    }
}
