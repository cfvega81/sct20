using System;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Models;
using SCT.CFDI.Models.v3_3;
using System.Collections.Generic;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class ProcesadorPago3_3_TDC_Ingreso_PagoUnaExhibicion : IProcesadorPago
{
	public Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, ent.DimensionFecha fechaInfo, string token)
	{
     	Comprobante comp33 = (Comprobante)comprobante;
		comp33.Pagos.Add(new ent.ComprobantePago
		{
			Descuento = comp33.Saldo.Descuento,
			Estatus = ComprobantePagoEstatus.Pagado,
			FechaRegistroId = fechaInfo.DimensionFechaId,
			HoraRegistro = fecha.TimeOfDay,
			Importe = comp33.Saldo.SubTotal,
			Retenciones = comp33.Saldo.ImpuestosRetenidos,
			Traslados = comp33.Saldo.ImpuestosTrasladados,
			Token = token,
			UUID_Comprobante = comp33.Resultado.UUID,
			UUID_Pago = comp33.Resultado.UUID,
			Total = comp33.Saldo.Total
		});
		return Task.CompletedTask;
	}
}
