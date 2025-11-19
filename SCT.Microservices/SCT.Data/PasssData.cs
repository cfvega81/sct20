using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Data;

public class PasssData : BaseData, IPasssData, IData
{
	public PasssData(IConfiguration config)
		: base(config)
	{
	}

	public async Task<Pass> GetByUserID(int user_id)
	{
		return await dc.Passs.Where((Pass e) => e.UserId == user_id).FirstOrDefaultAsync();
	}

	public async Task<int> RegisterAsync(Pass pass)
	{
		dc.Add(pass);
		return await dc.SaveChangesAsync();
	}

	public async Task<int> UpdateAsync(Pass pass)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Pass passdb = await dc.Passs.Where((Pass e) => e.UserId == pass.UserId).FirstAsync();
		dc.Entry(passdb).CurrentValues.SetValues(pass);
		return await dc.SaveChangesAsync();
	}
}
