using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Logic;

public class LoggerLogic : ILoggerLogic
{
	private ILoggerData loggerData;

	public LoggerLogic(ILoggerData loggerData)
	{
		this.loggerData = loggerData;
	}

	public async Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		return await loggerData.GetPaginatedAsync(request);
	}
}
