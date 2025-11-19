using v33 = SCT.CFDI.Models.v3_3;
using v40 = SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using System;

namespace SCT.CFDI
{
    public static class CFDIExtensions
    {
        public static void RecoverCFDI(this SCT.Common.Entities.Comprobante me)
        {
            string version = me.Version;
            string text = version;
            ComprobanteAbstract cfdi = me.Version switch
            {
                Constants.CFDI.VER_3_3.VER => me.Cfdi.FromXml<v33.Comprobante>(),
                Constants.CFDI.VER_4_0.VER => me.Cfdi.FromXml<v40.Comprobante>(),
                _ => null
            };
            me.ComprobanteCfdi = cfdi;
        }

        public static decimal ObtenerImpuestosRetenidos(this ComprobanteAbstract me)
        {
            dynamic comprobante = me.Version switch
            {
                Constants.CFDI.VER_3_3.VER => me as v33.Comprobante,
                Constants.CFDI.VER_4_0.VER => me as v40.Comprobante,
                _ => null
            };
            return comprobante.Impuestos.TotalImpuestosRetenidos.ToDecimal();
        }

        public static decimal ObtenerImpuestosTrasladados(this ComprobanteAbstract me)
        {
            dynamic comprobante = me.Version switch
            {
                Constants.CFDI.VER_3_3.VER => me as v33.Comprobante,
                Constants.CFDI.VER_4_0.VER => me as v40.Comprobante,
                _ => null
            };
            return comprobante.Impuestos.TotalImpuestosTrasladados.ToDecimal();
        }

        public static decimal ObtenerLimiteInferior(decimal importePagado, decimal tipoCambio, decimal decimalesImportePagado, decimal decimalesTipoCambio)
        {
            var dimportePagado = (double)importePagado;
            var dtipoCambio = (double)tipoCambio;
            var ddecimalesImportePagado = (double)decimalesImportePagado;
            var ddecimalesTipoCambio = (double)decimalesTipoCambio;
            var limite_inferior =
                (dimportePagado - (Math.Pow(10, -ddecimalesImportePagado) / 2)) /
                (dtipoCambio + (Math.Pow(10, -ddecimalesTipoCambio) / 2) - 0.0000000001);
            return (decimal)limite_inferior;
        }

        public static decimal ObtenerLimiteSuperior(decimal importePagado, decimal tipoCambio, decimal decimalesImportePagado, decimal decimalesTipoCambio)
        {
            var dimportePagado = (double)importePagado;
            var dtipoCambio = (double)tipoCambio;
            var ddecimalesImportePagado = (double)decimalesImportePagado;
            var ddecimalesTipoCambio = (double)decimalesTipoCambio;
            var limite_superior =
                (dimportePagado + (Math.Pow(10, -ddecimalesImportePagado) / 2) - 0.0000000001) /
                (dtipoCambio - (Math.Pow(10, -ddecimalesTipoCambio) / 2));
            return (decimal)limite_superior;
        }

        public static bool Validar_LI_LS(decimal importePagado, decimal tipoCambio, decimal decimalesImportePagado, decimal decimalesTipoCambio)
        {
            return importePagado >= ObtenerLimiteInferior(importePagado, tipoCambio, decimalesImportePagado, decimalesTipoCambio)
                && importePagado <= ObtenerLimiteSuperior(importePagado, tipoCambio, decimalesImportePagado, decimalesTipoCambio);
        }
    }
}
