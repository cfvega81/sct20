using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Data;

public class FEData : BaseData, IFEData, IData
{
	public FEData(IConfiguration config)
		: base(config)
	{
	}

	public void AddDataAsync(FECatalog entity)
	{
		dc.FECatalogs.Add(entity);
	}

	public async Task<bool> DeleteDataAsync(string type, string ver, string stype)
	{
		IQueryable<FECatalog> q = dc.FECatalogs.Where((FECatalog e) => e.Type == type && e.Ver == ver && e.SType == stype);
		dc.RemoveRange(q);
		return await dc.SaveChangesAsync() > 0;
	}

	public async Task<PaginatedResponse<JsonDocument>> GetPaginatedAsync<TEntity>(string type, string ver, string stype, PaginatedRequest request) where TEntity : class
	{
		IQueryable<TEntity> q = null;
		Expression<Func<TEntity, JsonDocument>> select = null;
		DbSet<TEntity> dbSet = dc.Set<TEntity>();
		DbSet<TEntity> dbSet2 = dbSet;
		if (dbSet2 is IQueryable<FECatalog>)
		{
			q = dc.FECatalogs.Where((FECatalog e) => e.Type == type && e.Ver == ver && e.SType == stype) as IQueryable<TEntity>;
			Expression<Func<FECatalog, JsonDocument>> qSelect = (FECatalog e) => e.Data;
			select = qSelect as Expression<Func<TEntity, JsonDocument>>;
		}
		return await new PaginatedData().GetPaginatedJsonAsync(q, request, select);
	}

	public async Task<bool> SaveDataAsync()
	{
		return await dc.SaveChangesAsync() > 0;
	}
}
