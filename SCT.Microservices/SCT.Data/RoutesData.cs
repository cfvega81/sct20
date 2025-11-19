using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class RoutesData : BaseData, IRoutesData, IData
{
	public RoutesData(IConfiguration config)
		: base(config)
	{
	}

	public async Task<Route> GetAsync(string path)
	{
		return await dc.Routes.Where((Route e) => e.Path.ToLower() == path.ToLower()).FirstOrDefaultAsync();
	}

	public async Task<Access> GetAccessAsync(string path)
	{
		return await dc.Accesses.Where((Access e) => e.Name.ToLower() == path.ToLower()).FirstOrDefaultAsync();
	}

	public IQueryable<Route> GetAllAsync()
	{
		return dc.Routes;
	}

	public IQueryable<Access> GetAllAccessAsync()
	{
		return dc.Accesses;
	}

	public async Task<bool> UserHasAsync(int route_id, int user_id)
	{
		IQueryable<int> q = from e in dc.Users.Where((User e) => true).Take(1)
			select UsersData.HasRoute(route_id, user_id);
		return await q.FirstOrDefaultAsync() > 0;
	}

	public async Task<bool> UserHasAccessAsync(int access_id, int user_id)
	{
		IQueryable<int> q = from e in dc.Users.Where((User e) => true).Take(1)
			select UsersData.HasAccess(access_id, user_id);
		return await q.FirstOrDefaultAsync() > 0;
	}

	public IQueryable<Route> GetAsync(int user_id)
	{
		IQueryable<Route> qr1 = from r in dc.UsersRoutes
			where r.UserId == user_id
			select r.Route;
		IQueryable<Route> qr2 = from r in dc.RoutesRoles
			join u in dc.UsersRoles on r.RolId equals u.RolId
			where u.UserId == user_id
			select r.Route;
		return qr1.Union(qr2);
	}

	public async Task RegisterAsync(Route info)
	{
		dc.Routes.Add(info);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Route info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Route _saved = await dc.Routes.FindAsync(info.RouteId);
		dc.Entry(_saved).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task RegisterAsync(Access info)
	{
		dc.Accesses.Add(info);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Access info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Access _saved = await dc.Accesses.FindAsync(info.AccessId);
		dc.Entry(_saved).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

    public async Task RemoveAsync(RouteRol routeRol)
    {
        dc.ChangeTracker.AutoDetectChangesEnabled = true;
        dc.Remove(routeRol);
        await dc.SaveChangesAsync();
        dc.ChangeTracker.AutoDetectChangesEnabled = false;
    }
}
