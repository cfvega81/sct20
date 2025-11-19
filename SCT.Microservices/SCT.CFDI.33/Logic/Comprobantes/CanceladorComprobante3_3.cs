using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Settings;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class CanceladorComprobante3_3 : ICanceladorComprobante
{
    private readonly ISCTData data;
    private readonly ContableModel contable;
    private readonly ILogger logger;

    public CanceladorComprobante3_3(ISCTData data, ContableModel contable, ILogger logger)
    {
        this.data = data;
        this.contable = contable;
        this.logger = logger;
    }

    public string Version { get { return Constants.CFDI.VER_3_3.VER; } }

	public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha)> Cancelar(CancelarComprobanteModel model, string token)
	{
		DateTime fecha = DateTime.Now;
		DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
		List<Guid> uuids = model.Detalle.Select((e) => e.Uuid).ToList();
		foreach (Comprobante comprobanteInfo in await (from e in data.Query<Comprobante>()
			where uuids.Contains(e.UUID)
			select e).ToListAsync())
		{
			if (comprobanteInfo.Estatus != ComprobanteEstatus.EnProcesoCancelacion)
			{
				comprobanteInfo.RecoverCFDI();
				dynamic comprobante = comprobanteInfo.ComprobanteCfdi;
				comprobante.Resultado = new ResultadoTimbrado
				{
					UUID = comprobanteInfo.UUID
				};
				yield return (comprobante, fecha, fechaInfo);
			}
		}
	}

	public async IAsyncEnumerable<(Comprobante, ComprobanteAbstract, DateTime, DimensionFecha)> VerificarCancelacion()
	{
		DateTime fecha = DateTime.Now;
		DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
		foreach (Comprobante comprobanteInfo in await (from e in data.Query<Comprobante>()
			where e.Estatus == ComprobanteEstatus.EnProcesoCancelacion
			select e).ToListAsync())
		{
			comprobanteInfo.RecoverCFDI();
			dynamic comprobante = comprobanteInfo.ComprobanteCfdi;
			comprobante.Resultado = new ResultadoTimbrado
			{
				UUID = comprobanteInfo.UUID
			};
			yield return (comprobanteInfo, comprobante, fecha, fechaInfo);
		}
	}
}
