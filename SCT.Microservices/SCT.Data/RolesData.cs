using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class RolesData : BaseData, IRolesData, IData
{
	public RolesData(IConfiguration configuration)
		: base(configuration)
	{
	}

	public IQueryable<Rol> GetAllAsync()
	{
		return dc.Roles;
	}

	public IQueryable<AccessRol> GetAllAccessesAsync()
	{
		return dc.AccessesRoles;
	}

	public IQueryable<RouteRol> GetAllRoutesAsync()
	{
		return dc.RoutesRoles;
	}

	public async Task RegisterAsync(Rol info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		dc.Entry(info).State = EntityState.Added;
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task UpdateAsync(Rol info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Rol infodb = await dc.Roles.FindAsync(info.RolId);
		dc.Entry(infodb).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task RegisterAsync(AccessRol info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		dc.Entry(info).State = EntityState.Added;
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}
}
