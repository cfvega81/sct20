using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts;

public interface ISessionData : IData
{
	Task CloseAsync(int user_id, string from_token);

	Task CreateAsync(Session sesion);

	Task ExpireAsync();

	Task<Session> GetAsync(string token);

	Task<bool> IsActiveAsync(string token);

	Task UpdateAsync(Session sesion);

	Task UpdateAsync(string token, Session sesion);
}
