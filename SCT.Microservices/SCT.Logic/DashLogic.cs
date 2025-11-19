using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Data;

namespace SCT.Logic;

public class DashLogic : IDashLogic
{
	private readonly ILogger<CuotaLogic> logger;
    private readonly ISCTData data;


    public DashLogic(ILogger<CuotaLogic> logger, ISCTData data)
	{
		this.logger = logger;
        this.data = data;
	}

	public async Task<GenericResponse<BillingModel>> GetBillingAsync()
	{
		IQueryable<DashboardMensual> q = from c in data.DashboardCuotasMensual()
			join v in data.DashboardViajesMensual() on new { c.Anio, c.Mes } equals new { v.Anio, v.Mes }
			orderby c.Anio descending, c.Mes descending
			select new DashboardMensual
			{
				Anio = c.Anio,
				Mes = c.Mes,
				MesNombre = c.MesNombre,
				Importe = c.Importe + v.Importe
			};
		List<DashboardMensual> res = await q.ToListAsync();
		res.Reverse();
		BillingModel model = new BillingModel
		{
			Labels = res.Select((DashboardMensual e) => $"{e.MesNombre} {e.Anio}").ToList(),
			Datasets = new List<BillingDatasetModel>
			{
				new BillingDatasetModel
				{
					Label = "Facturación",
					Data = res.Select((DashboardMensual e) => e.Importe).ToList()
				}
			}
		};
		return new GenericResponse<BillingModel>
		{
			Status = true,
			Message = "",
			Data = model
		};
	}

	public async Task<GenericResponse<decimal>> GetQuotaBillingAsync(int anio, int mes)
	{
		DashboardMensual res = await (from e in data.DashboardCuotasMensual()
			where e.Mes == DateTime.Now.Month
			select e).FirstOrDefaultAsync();
		return new GenericResponse<decimal>
		{
			Status = true,
			Message = "",
			Data = res.Importe
		};
	}

	public async Task<GenericResponse<decimal>> GetTravelBillingAsync(int anio, int mes)
	{
		DashboardMensual res = await (from e in data.DashboardViajesMensual()
			where e.Mes == DateTime.Now.Month
			select e).FirstOrDefaultAsync();
		return new GenericResponse<decimal>
		{
			Status = true,
			Message = "",
			Data = res.Importe
		};
	}
}
