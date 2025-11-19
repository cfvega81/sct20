using System.Collections.Generic;
using System.Xml.Serialization;
using SCT.Common.Entities;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Operations;

namespace SCT.Common.Contracts
{
    public abstract class ComprobanteAbstract
    {
        [XmlAttribute] public string Sello { get; set; }
        [XmlAttribute] public string NoCertificado { get; set; }
        [XmlAttribute] public string Certificado { get; set; }
        [XmlAttribute] public string TipoDeComprobante { get; set; }
        [XmlAttribute] public string MetodoPago { get; set; }
        [XmlAttribute] public string FormaPago { get; set; }
        [XmlAttribute] public string Serie { get; set; }
        [XmlAttribute] public string Folio { get; set; }
        [XmlAttribute] public string Version { get; set; }
        [XmlAttribute] public string SubTotal { get; set; }
        [XmlAttribute] public string Total { get; set; }
        [XmlAttribute] public string Descuento { get; set; }

        [XmlIgnore] public CalcularContrareciboViajeModel Saldo { get; set; }
        [XmlIgnore] public ResultadoTimbrado Timbrado { get; set; }
        [XmlIgnore] public ResultadoCancelacion Cancelacion { get; set; }
        [XmlIgnore] public List<ComprobanteCuota> Cuotas { get; set; }
        [XmlIgnore] public List<ComprobanteViaje> Viajes { get; set; }
        [XmlIgnore] public List<ComprobantePago> Pagos { get; set; }
        [XmlIgnore] public List<ComprobanteNotaCredito> NotasCredito { get; set; }
        [XmlIgnore] public List<ComprobanteLiquidacion> Liquidaciones { get; set; }
        [XmlIgnore] public List<ComprobanteImpuesto> ComprobanteImpuestos { get; set; }
    }
}
