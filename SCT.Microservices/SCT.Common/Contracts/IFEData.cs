using System.Text.Json;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IFEData : IData
{
	void AddDataAsync(FECatalog entity);

	Task<bool> SaveDataAsync();

	Task<bool> DeleteDataAsync(string type, string ver, string stype);

	Task<PaginatedResponse<JsonDocument>> GetPaginatedAsync<TEntity>(string type, string ver, string stype, PaginatedRequest request) where TEntity : class;
}
