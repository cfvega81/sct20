using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Data;

public class EmployeeData : BaseData, IEmployeeData, IData
{
	public EmployeeData(IConfiguration config)
		: base(config)
	{
	}

	public IQueryable<Employee> GetAll()
	{
		return dc.Employees;
	}

	public async Task<Employee> GetAsync(int user_id)
	{
		return await (from e in GetAll()
			where e.UserId == user_id
			select e).FirstOrDefaultAsync();
	}

	public async Task<Employee> GetByEmailAsync(string email)
	{
		return await (from e in dc.Employees.Include("User")
			where e.User.Email.ToLower() == email.ToLower()
			select e).FirstOrDefaultAsync();
	}

	public async Task RegisterAsync(Employee employee)
	{
		employee.User.CreatedOn = DateTime.Now;
		employee.User.Status = 1;
		dc.Employees.Add(employee);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Employee employee)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Employee _employee = await dc.Employees.FindAsync(employee.EmployeeId);
		dc.Entry(_employee).CurrentValues.SetValues(employee);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}

	public async Task<PaginatedResponse<EmployeePaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		IQueryable<Employee> q = from e in dc.Employees.Include("User")
			where true
			select e;
		Dictionary<string, string> aliases = new Dictionary<string, string>
		{
			{ "email", "User" },
			{ "firstname", null },
			{ "lastname_f", null },
			{ "lastname_m", null },
			{ "phone", null },
			{ "status", "User" }
		};
		Dictionary<string, string> operators = new Dictionary<string, string>
		{
			{ "email", "like" },
			{ "firstname", "like" },
			{ "lastname_f", "like" },
			{ "lastname_m", "like" },
			{ "phone", "like" },
			{ "status", "=" }
		};
		return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (Employee e) => new EmployeePaginated
		{
			Email = e.User.Email,
			Firstname = e.Firstname,
			LastnameF = e.LastnameF,
			LastnameM = e.LastnameM,
			Phone = e.Phone,
			Status = e.User.Status
		});
	}
}
