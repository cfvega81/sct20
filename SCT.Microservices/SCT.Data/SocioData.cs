using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;

namespace SCT.Data;

public class SocioData : BaseData, ISocioData, IData
{
	public SocioData(IConfiguration config)
		: base(config)
	{
	}

	public IQueryable<Socio> GetAll()
	{
		return dc.Socios;
	}

	public async Task<Socio> GetAsync(int id)
	{
		return await dc.Socios.Where((Socio e) => e.SocioId == id).FirstOrDefaultAsync();
	}

	public async Task<PaginatedResponse<SocioPaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		var q = dc.Socios.Select((Socio s) => new
		{
			RazonSocial = s.RazonSocial,
			Rfc = s.Rfc,
			SocioId = s.SocioId,
			Telefono = s.Telefono,
			Estatus = s.Estatus,
			CreatedOn = s.CreatedOn,
			sp = dc.SociosPermisos.Where((SocioPermiso e) => e.SocioId == s.SocioId).Count(),
			sc = dc.SociosCamiones.Where((SocioCamion e) => e.SocioId == s.SocioId).Count()
		});
		Dictionary<string, string> aliases = new Dictionary<string, string>
		{
			{ "razonSocial", null },
			{ "rfc", null },
			{ "telefono", null },
			{ "status", null },
			{ "createOn", null },
			{ "numPermisos", null },
			{ "numCamiones", null }
		};
		Dictionary<string, string> operators = new Dictionary<string, string>
		{
			{ "razonSocial", "like" },
			{ "rfc", "like" },
			{ "telefono", "like" },
			{ "status", "=" },
			{ "createOn", "=" },
			{ "numPermisos", "<=" },
			{ "numCamiones", "<=" }
		};
		return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => new SocioPaginated
		{
			RazonSocial = e.RazonSocial,
			Rfc = e.Rfc,
			SocioId = e.SocioId,
			Telefono = e.Telefono,
			Estatus = e.Estatus,
			CreatedOn = e.CreatedOn,
			NumCamiones = e.sc,
			NumPermisos = e.sp
		});
	}

	public IQueryable<Socio> GetPredicate(Expression<Func<Socio, bool>> expression)
	{
		return dc.Socios.Where(expression);
	}

	public async Task RegisterAsync(Socio info)
	{
		info.CreatedOn = DateTime.Now;
		info.Estatus = Estatus.Activa;
		dc.Socios.Add(info);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Socio info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Socio _saved = await dc.Socios.FindAsync(info.SocioId);
		info.TokenCreate = _saved.TokenCreate;
		dc.Entry(_saved).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public IQueryable<CamionSocioModel> ObtenerSociosCamiones()
	{
		return dc.ObtenerSociosCamiones();
	}
}
