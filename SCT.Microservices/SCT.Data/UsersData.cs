using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class UsersData : BaseData, IUsersData, IData
{
	public UsersData(IConfiguration config)
		: base(config)
	{
	}

	public async Task<IQueryable<User>> GetAllAsync()
	{
		return await Task.Run(() => dc.Users);
	}

	public async Task<User> GetAsync(int user_id)
	{
		return await dc.Users.FindAsync(user_id);
	}

	public async Task<User> GetByEmailAsync(string email)
	{
		return await dc.Users.Where((User e) => e.Email.ToLower() == email.ToLower()).FirstOrDefaultAsync();
	}

	public async Task<bool> IsActiveAsync(int user_id)
	{
		return await dc.Users.Where((User e) => e.UserId == user_id && e.Status != 0).AnyAsync();
	}

	public async Task UpdateAsync(string email, User user)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		User userdb = await dc.Users.FindAsync(user.UserId);
		dc.Entry(userdb).CurrentValues.SetValues(user);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task RegisterAsync(User user)
	{
		dc.Users.Add(user);
		await dc.SaveChangesAsync();
	}

	public static int HasRoute(int p_route_id, int p_user_id)
	{
		throw new NotSupportedException();
	}

	public static int HasAccess(int p_access_id, int p_user_id)
	{
		throw new NotSupportedException();
	}

    public async Task RemoveAsync(UserRol userRol)
    {
        dc.ChangeTracker.AutoDetectChangesEnabled = true;
        dc.Remove(userRol);
        await dc.SaveChangesAsync();
        dc.ChangeTracker.AutoDetectChangesEnabled = false;
    }
}
