using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IPermisoLogic
{
	Task<GenericResponse> ActivateAsync(int id, string token, int authId);
	GenericResponse<IEnumerable<Permiso>> GetAll();
	Task<GenericResponse<Permiso>> GetAsync(int id);
	Task<PaginatedResponse<PermisoPaginated>> GetPaginatedAsync(PaginatedRequest request);
	Task<GenericResponse> RegisterAsync(Permiso info, string token, int authId);
	Task<GenericResponse> SuspendAsync(int id, string token, int authId);
	Task<GenericResponse> UpdateAsync(Permiso info, string token, int authId);
    Task<GenericResponse<IList<Permiso>>> GetUnassigned();
    Task<GenericResponse<IList<Permiso>>> GetUntrucked(int id);
	Task<GenericResponse<IList<Permiso>>> GetAssigned(int id);
	Task<GenericResponse> SaveAsync(int socioId, int[] permisos, string token, (int, string) auth);
	Task<GenericResponse> GetManyAsync(int[] ids);
    Task<GenericResponse> FindAsync(FindPermisoModel request);
}
