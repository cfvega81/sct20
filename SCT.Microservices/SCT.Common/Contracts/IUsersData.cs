using System.Linq;
using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts;

public interface IUsersData : IData
{
	Task<IQueryable<User>> GetAllAsync();

	Task<User> GetAsync(int user_id);

	Task<User> GetByEmailAsync(string email);

	Task<bool> IsActiveAsync(int user_id);

	Task RegisterAsync(User user);

	Task UpdateAsync(string email, User user);
}
