using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ILoggerData : IData
{
	Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task<Logger> LogAsync(string token, string path);

	Task UpdateAsync(long logger_id, string result);
}
