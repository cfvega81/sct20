using System.Linq;
using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts;

public interface IRoutesData : IData
{
	Task<Access> GetAccessAsync(string path);

	IQueryable<Route> GetAllAsync();

	IQueryable<Route> GetAsync(int user_id);

	IQueryable<Access> GetAllAccessAsync();

	Task<Route> GetAsync(string path);

	Task<bool> UserHasAccessAsync(int access_id, int user_id);

	Task<bool> UserHasAsync(int route_id, int user_id);
    Task RemoveAsync(RouteRol routeRol);
}
