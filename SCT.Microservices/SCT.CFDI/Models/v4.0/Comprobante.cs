using System.Collections.Generic;
using System.Xml.Serialization;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models.Operations;

namespace SCT.CFDI.Models.v4_0;

[XmlRoot("Comprobante", Namespace = "http://www.sat.gob.mx/cfd/4")]
public class Comprobante : ComprobanteAbstract
{
    #region Atributos
    [XmlAttribute] public string Fecha { get; set; }
    [XmlAttribute] public string CondicionesDePago { get; set; }
    [XmlAttribute] public string Moneda { get; set; }
    [XmlAttribute] public string TipoCambio { get; set; }
    [XmlAttribute] public string Exportacion { get; set; }
    [XmlAttribute] public string LugarExpedicion { get; set; }
    [XmlAttribute] public string Confirmacion { get; set; }
    #endregion

    #region Elementos
    [XmlElement] public InformacionGlobal InformacionGlobal { get; set; }
    [XmlElement] public CfdiRelacionados CfdiRelacionados { get; set; }
    [XmlElement] public Emisor Emisor { get; set; }
    [XmlElement] public Receptor Receptor { get; set; }
    [XmlElement] public Conceptos Conceptos { get; set; }
    [XmlElement] public Impuestos Impuestos { get; set; }
    [XmlElement] public Complemento_Normal Complemento { get; set; }
    [XmlElement] public Addenda Addenda { get; set; }
    #endregion

    public Comprobante()
    {
        Version = Constants.CFDI.VER_4_0.VER;
        Cuotas = new List<ComprobanteCuota>();
        Pagos = new List<ComprobantePago>();
        Viajes = new List<ComprobanteViaje>();
        Liquidaciones = new List<ComprobanteLiquidacion>();
        Saldo = new CalcularContrareciboViajeModel();
    }
}


[XmlRoot("Comprobante", Namespace = "http://www.sat.gob.mx/cfd/4")]
public class Comprobante4_CP2 : ComprobanteAbstract
{
    #region Atributos
    [XmlAttribute] public string Fecha { get; set; }
    [XmlAttribute] public string CondicionesDePago { get; set; }
    [XmlAttribute] public string Moneda { get; set; }
    [XmlAttribute] public string TipoCambio { get; set; }
    [XmlAttribute] public string Exportacion { get; set; }
    [XmlAttribute] public string LugarExpedicion { get; set; }
    [XmlAttribute] public string Confirmacion { get; set; }
    #endregion

    #region Elementos
    [XmlElement] public InformacionGlobal InformacionGlobal { get; set; }
    [XmlElement] public CfdiRelacionados CfdiRelacionados { get; set; }
    [XmlElement] public Emisor Emisor { get; set; }
    [XmlElement] public Receptor Receptor { get; set; }
    [XmlElement] public Conceptos Conceptos { get; set; }
    [XmlElement] public Impuestos Impuestos { get; set; }
    [XmlElement] public Complemento_CartaPorte2 Complemento { get; set; }
    [XmlElement] public Addenda Addenda { get; set; }
    #endregion

    public Comprobante4_CP2()
    {
        Version = Constants.CFDI.VER_4_0.VER;
        Cuotas = new List<ComprobanteCuota>();
        Pagos = new List<ComprobantePago>();
        Viajes = new List<ComprobanteViaje>();
        Liquidaciones = new List<ComprobanteLiquidacion>();
        Saldo = new CalcularContrareciboViajeModel();
    }
}


[XmlRoot("Comprobante", Namespace = "http://www.sat.gob.mx/cfd/4")]
public class Comprobante4_CP3 : ComprobanteAbstract
{
    #region Atributos
    [XmlAttribute] public string Fecha { get; set; }
    [XmlAttribute] public string CondicionesDePago { get; set; }
    [XmlAttribute] public string Moneda { get; set; }
    [XmlAttribute] public string TipoCambio { get; set; }
    [XmlAttribute] public string Exportacion { get; set; }
    [XmlAttribute] public string LugarExpedicion { get; set; }
    [XmlAttribute] public string Confirmacion { get; set; }
    #endregion

    #region Elementos
    [XmlElement] public InformacionGlobal InformacionGlobal { get; set; }
    [XmlElement] public CfdiRelacionados CfdiRelacionados { get; set; }
    [XmlElement] public Emisor Emisor { get; set; }
    [XmlElement] public Receptor Receptor { get; set; }
    [XmlElement] public Conceptos Conceptos { get; set; }
    [XmlElement] public Impuestos Impuestos { get; set; }
    [XmlElement] public Complemento_CartaPorte3 Complemento { get; set; }
    [XmlElement] public Addenda Addenda { get; set; }
    #endregion

    public Comprobante4_CP3()
    {
        Version = Constants.CFDI.VER_4_0.VER;
        Cuotas = new List<ComprobanteCuota>();
        Pagos = new List<ComprobantePago>();
        Viajes = new List<ComprobanteViaje>();
        Liquidaciones = new List<ComprobanteLiquidacion>();
        Saldo = new CalcularContrareciboViajeModel();
    }
}

[XmlRoot("Comprobante", Namespace = "http://www.sat.gob.mx/cfd/4")]
public class Comprobante4_CP3_1 : ComprobanteAbstract
{
    #region Atributos
    [XmlAttribute] public string Fecha { get; set; }
    [XmlAttribute] public string CondicionesDePago { get; set; }
    [XmlAttribute] public string Moneda { get; set; }
    [XmlAttribute] public string TipoCambio { get; set; }
    [XmlAttribute] public string Exportacion { get; set; }
    [XmlAttribute] public string LugarExpedicion { get; set; }
    [XmlAttribute] public string Confirmacion { get; set; }
    #endregion

    #region Elementos
    [XmlElement] public InformacionGlobal InformacionGlobal { get; set; }
    [XmlElement] public CfdiRelacionados CfdiRelacionados { get; set; }
    [XmlElement] public Emisor Emisor { get; set; }
    [XmlElement] public Receptor Receptor { get; set; }
    [XmlElement] public Conceptos Conceptos { get; set; }
    [XmlElement] public Impuestos Impuestos { get; set; }
    [XmlElement] public Complemento_CartaPorte3_1 Complemento { get; set; }
    [XmlElement] public Addenda Addenda { get; set; }
    #endregion

    public Comprobante4_CP3_1()
    {
        Version = Constants.CFDI.VER_4_0.VER;
        Cuotas = new List<ComprobanteCuota>();
        Pagos = new List<ComprobantePago>();
        Viajes = new List<ComprobanteViaje>();
        Liquidaciones = new List<ComprobanteLiquidacion>();
        Saldo = new CalcularContrareciboViajeModel();
    }
}
