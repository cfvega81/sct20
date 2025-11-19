using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IBancoLogic
{
    Task<GenericResponse> ActivateAsync(int id, string token);

    GenericResponse<IEnumerable<Banco>> GetAll();
    GenericResponse<IEnumerable<Banco>> GetFromEstatus(Estatus estatus);

    Task<GenericResponse<Banco>> GetAsync(int id);

    Task<PaginatedResponse<BancoPaginated>> GetPaginatedAsync(PaginatedRequest request);

    Task<GenericResponse> RegisterAsync(Banco info, string token);

    Task<GenericResponse> SuspendAsync(int id, string token);

    Task<GenericResponse> UpdateAsync(Banco info, string token);
}
