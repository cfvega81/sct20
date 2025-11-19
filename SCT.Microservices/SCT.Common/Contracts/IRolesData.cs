using System.Linq;
using System.Threading.Tasks;
using SCT.Common.Entities;

namespace SCT.Common.Contracts;

public interface IRolesData : IData
{
	IQueryable<Rol> GetAllAsync();

	Task RegisterAsync(Rol info);

	Task UpdateAsync(Rol info);

	Task RegisterAsync(AccessRol info);
}
