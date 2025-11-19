using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class AuthorizeData : BaseData, IAuthorizeData, IData
{
	public AuthorizeData(IConfiguration config)
		: base(config)
	{
	}

	public async Task<Authorization> GetAsync(string token)
	{
		return await QueryAsync((Authorization e) => e.Token == token).FirstOrDefaultAsync();
	}

    public async Task<Authorization> GetAsync(int id)
    {
        return await QueryAsync((Authorization e) => e.AuthorizationId == id).FirstOrDefaultAsync();
    }

    public IQueryable<Authorization> QueryAsync(Expression<Func<Authorization, bool>> expression)
	{
		return dc.Authorizations.Where(expression);
	}

	public async Task RegisterAsync(Authorization info)
	{
		dc.Add(info);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Authorization info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Authorization infodb = await dc.Authorizations.FindAsync(info.AuthorizationId);
		dc.Entry(infodb).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}
}
