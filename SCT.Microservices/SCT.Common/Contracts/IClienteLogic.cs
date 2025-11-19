using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IClienteLogic
{
	Task<GenericResponse> ActivateAsync(int id);

	GenericResponse<IEnumerable<Cliente>> GetAll();

	Task<GenericResponse<Cliente>> GetAsync(int id);

	Task<PaginatedResponse<ClientePaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task<GenericResponse> RegisterAsync(Cliente info, string token);

	Task<GenericResponse> SuspendAsync(int id, string token);

	Task<GenericResponse> UpdateAsync(Cliente info, string token);

	Task<GenericResponse> ChangeRfcAsync(int id, CambiarRFCModel model, string token, (int, string) auth);
}
