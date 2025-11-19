using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IRouteLogic
{
	Task<GenericResponse<Access>> GetAccessAsync(string path);

	Task<GenericResponse<IEnumerable<Route>>> GetAllAsync();

	Task<GenericResponse<IEnumerable<Route>>> GetAsync(int user_id);

	Task<GenericResponse<Route>> GetAsync(string path);

	Task<bool> UserHasAccessAsync(int access_id, int user_id);

	Task<bool> UserHasAsync(int route_id, int user_id);

	Task<bool> ValidateAccess(string token, string path);
}
