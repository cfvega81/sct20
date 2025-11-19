using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ICajaLogic
{
	Task RegistrarMovimientoAsync(Caja caja);
	Task<PaginatedResponse<CajaPaginated>> GetPaginatedAsync(PaginatedRequest request);
    Task<decimal> ObtenerSaldoCajaAsync();
}
