using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class SessionData : BaseData, ISessionData, IData
{
	public SessionData(IConfiguration config)
		: base(config)
	{
	}

	public async Task ExpireAsync()
	{
		IQueryable<int> q = from e in dc.Users.Where((User e) => true).Take(1)
			select Expire();
		await q.FirstOrDefaultAsync();
	}

	public async Task CloseAsync(int user_id, string from_token)
	{
		IQueryable<int> q = from e in dc.Users.Where((User e) => true).Take(1)
			select Close(user_id, from_token);
		await q.FirstOrDefaultAsync();
	}

	public async Task CreateAsync(Session sesion)
	{
		dc.Add(sesion);
		await dc.SaveChangesAsync();
	}

	public async Task<Session> GetAsync(string token)
	{
		return await dc.Sessions.Where((Session e) => e.Token == token).FirstOrDefaultAsync();
	}

	public async Task<bool> IsActiveAsync(string token)
	{
		return await dc.Sessions.Where((Session e) => e.Token == token && e.Status != 0).AnyAsync();
	}

	public async Task UpdateAsync(Session sesion)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Session sesiondb = await dc.Sessions.FindAsync(sesion.Id);
		dc.Entry(sesiondb).CurrentValues.SetValues(sesion);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task UpdateAsync(string token, Session sesion)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Session sesiondb = await dc.Sessions.Where((Session e) => e.Token == token).FirstAsync();
		dc.Entry(sesiondb).CurrentValues.SetValues(sesion);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public static int Expire()
	{
		throw new NotSupportedException();
	}

	public static int Close(int p_user_id, string p_from_token)
	{
		throw new NotSupportedException();
	}
}
