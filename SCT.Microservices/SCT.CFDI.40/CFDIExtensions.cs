using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace SCT.CFDI._40
{
    public static class CFDIExtensions
    {
        public static void RecoverCFDI(this SCT.Common.Entities.Comprobante me)
        {
            string version = me.Version;
            ComprobanteAbstract cfdi = version switch
            {
                Constants.CFDI.VER_3_3.VER => me.Cfdi.FromXml<SCT.CFDI.Models.v3_3.Comprobante>(),
                Constants.CFDI.VER_4_0.VER => me.Cfdi.FromXml<Comprobante>(),
                _ => throw new Exception($"La versión {version} no está reconocida")
            };
            me.ComprobanteCfdi = cfdi;
        }

        public static decimal ObtenerImpuestosRetenidos(this ComprobanteAbstract me)
        {
            return (me as Comprobante).Impuestos.TotalImpuestosRetenidos.ToDecimal();
        }

        public static decimal ObtenerImpuestosTrasladados(this ComprobanteAbstract me)
        {
            return (me as Comprobante).Impuestos.TotalImpuestosTrasladados.ToDecimal();
        }
    }
}
