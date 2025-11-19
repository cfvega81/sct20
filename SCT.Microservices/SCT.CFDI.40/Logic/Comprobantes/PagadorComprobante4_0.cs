using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class PagadorComprobante4_0 : IPagadorComprobante
{
    public string Version { get { return Constants.CFDI.VER_4_0.VER; } }
    public async Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token)
    {
        IProcesadorPago procesador = ObtenerProcesadorPago(comprobante.TipoDeComprobante, comprobante.MetodoPago);
        await procesador.Pagar(comprobante, pagos, fecha, fechaInfo, token);
    }

    IProcesadorPago ObtenerProcesadorPago(string tipoComprobante, string metodoPago)
        => (tipoComprobante, metodoPago) switch
        {
            (Constants.CFDI.VER_4_0.TDC.INGRESO, Constants.CFDI.VER_4_0.MDP.PPD) => new ProcesadorPago4_0_TDC_Ingreso_PendientePorDefinir(),
            (Constants.CFDI.VER_4_0.TDC.INGRESO, Constants.CFDI.VER_4_0.MDP.PUE) => new ProcesadorPago4_0_TDC_Ingreso_PagoUnaExhibicion(),
            (Constants.CFDI.VER_4_0.TDC.NOMINA, Constants.CFDI.VER_4_0.MDP.PUE) => new ProcesadorPago4_0_TDC_Nomina_PagoUnaExhibicion(),
            (Constants.CFDI.VER_4_0.TDC.PAGO, _) => new ProcesadorPago4_0_TDC_Pago(),
            (_, _) => null
        };
}
