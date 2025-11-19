using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ICamionLogic
{
	Task<GenericResponse> ActivateAsync(int id, string token);

	GenericResponse<IEnumerable<Camion>> GetAll();

	Task<GenericResponse<Camion>> GetAsync(int id);

	Task<PaginatedResponse<CamionPaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task<GenericResponse> RegisterAsync(Camion info, string token);

	Task<GenericResponse> SuspendAsync(int id, string token);

	Task<GenericResponse> UpdateAsync(Camion info, string token);

	Task<GenericResponse<IList<Camion>>> GetUnassigned();

	Task<GenericResponse<IList<Camion>>> GetAssigned(int id);

	Task<GenericResponse> SaveAsync(int socioId, SaveTruck[] camiones, string token);
}
