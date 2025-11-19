using System.Threading.Tasks;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ILoggerLogic
{
	Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request);
}
