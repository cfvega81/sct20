using SCT.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.LoggerMS.Logic
{
    public interface ILoggerLogic
    {
        Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request);
    }

    public class LoggerLogic : ILoggerLogic
    {
        Data.LoggerData loggerData;

        public LoggerLogic(Data.ILoggerData loggerData)
        {
            this.loggerData = (Data.LoggerData)loggerData;
        }

        public async Task<PaginatedResponse<LoggerPaginated>> GetPaginatedAsync(PaginatedRequest request)
        {
            return await loggerData.GetPaginatedAsync(request);
        }

    }
}
