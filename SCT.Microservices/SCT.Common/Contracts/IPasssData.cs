using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts;

public interface IPasssData : IData
{
	Task<Pass> GetByUserID(int user_id);

	Task<int> RegisterAsync(Pass pass);

	Task<int> UpdateAsync(Pass pass);
}
