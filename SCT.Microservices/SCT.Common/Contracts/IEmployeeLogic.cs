using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface IEmployeeLogic
{
	Task<GenericResponse> ActivateAsync(int user_id);

	GenericResponse<IEnumerable<Employee>> GetAll();

	Task<GenericResponse<Employee>> GetAsync(int user_id);

	Task<GenericResponse<Employee>> GetByEmailAsync(string email);

	Task<PaginatedResponse<EmployeePaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task<GenericResponse> RegisterAsync(Employee employee);

	Task<GenericResponse> SuspendAsync(int user_id);

	Task<GenericResponse> UpdateAsync(Employee employee);
}
