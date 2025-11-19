using System.Linq;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IClienteData : IData
{
	IQueryable<Cliente> GetAll();

	Task<Cliente> GetAsync(int id);

	Task<PaginatedResponse<ClientePaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task RegisterAsync(Cliente info);

	Task UpdateAsync(Cliente info);
}
