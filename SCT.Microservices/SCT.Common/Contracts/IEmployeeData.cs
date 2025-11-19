using System.Linq;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IEmployeeData : IData
{
	IQueryable<Employee> GetAll();

	Task<Employee> GetAsync(int user_id);

	Task<Employee> GetByEmailAsync(string email);

	Task<PaginatedResponse<EmployeePaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task RegisterAsync(Employee employee);

	Task UpdateAsync(Employee employee);
}
