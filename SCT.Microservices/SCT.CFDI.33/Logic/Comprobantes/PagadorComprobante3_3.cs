using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class PagadorComprobante3_3 : IPagadorComprobante
{
    public string Version { get { return Constants.CFDI.VER_3_3.VER; } }
	public async Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token)
	{
		IProcesadorPago procesador = ObtenerProcesadorPago(comprobante.TipoDeComprobante, comprobante.MetodoPago);
		await procesador.Pagar(comprobante, pagos, fecha, fechaInfo, token);
	}

    IProcesadorPago ObtenerProcesadorPago(string tipoComprobante, string metodoPago)
        => (tipoComprobante, metodoPago) switch
        {
            (Constants.CFDI.VER_3_3.TDC.INGRESO, Constants.CFDI.VER_3_3.MDP.PPD) => new ProcesadorPago3_3_TDC_Ingreso_PendientePorDefinir(),
            (Constants.CFDI.VER_3_3.TDC.INGRESO, Constants.CFDI.VER_3_3.MDP.PUE) => new ProcesadorPago3_3_TDC_Ingreso_PagoUnaExhibicion(),
            (Constants.CFDI.VER_3_3.TDC.PAGO, _) => new ProcesadorPago3_3_TDC_Pago(),
            (_, _) => null
        };
}
