using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using System.Threading.Tasks;

namespace SCT.Data;

public class AccessesData : BaseData, IData
{
    public AccessesData(IConfiguration configuration) : base(configuration)
    {

    }

    public async Task RemoveAsync(AccessRol accessRol)
    {
        dc.ChangeTracker.AutoDetectChangesEnabled = true;
        dc.Remove(accessRol);
        await dc.SaveChangesAsync();
        dc.ChangeTracker.AutoDetectChangesEnabled = false;
    }
}
