using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Logic;

public class EmployeeLogic : IEmployeeLogic
{
	private readonly IEmployeeData employeeData;

	private readonly IUsersData usersData;

	public EmployeeLogic(IEmployeeData _employeeData, IUsersData _usersData)
	{
		employeeData = _employeeData;
		usersData = _usersData;
	}

	public GenericResponse<IEnumerable<Employee>> GetAll()
	{
		return new GenericResponse<IEnumerable<Employee>>
		{
			Data = employeeData.GetAll(),
			Message = "Empleados obtenidos.",
			Status = true
		};
	}

	public async Task<GenericResponse<Employee>> GetAsync(int user_id)
	{
		Employee employee = await (from e in employeeData.GetAll()
			where e.UserId == user_id
			select e).FirstOrDefaultAsync();
		if (employee == null)
		{
			return (GenericResponse<Employee>)new GenericResponse
			{
				Status = false,
				Message = "Empleado no encontrado."
			};
		}
		Employee employee2 = employee;
		employee2.User = await usersData.GetAsync(user_id);
		return new GenericResponse<Employee>
		{
			Status = true,
			Message = "Empleado encontrado.",
			Data = employee
		};
	}

	public async Task<PaginatedResponse<EmployeePaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		return await employeeData.GetPaginatedAsync(request);
	}

	public async Task<GenericResponse<Employee>> GetByEmailAsync(string email)
	{
		GenericResponse<Employee> genericResponse = new GenericResponse<Employee>
		{
			Status = true,
			Message = "Empleado encontrado."
		};
		GenericResponse<Employee> genericResponse2 = genericResponse;
		genericResponse2.Data = await employeeData.GetByEmailAsync(email);
		return genericResponse;
	}

	public async Task<GenericResponse> RegisterAsync(Employee employee)
	{
		await employeeData.RegisterAsync(employee);
		return new GenericResponse
		{
			Status = true,
			Message = "Empleado registrado conéxito."
		};
	}

	public async Task<GenericResponse> UpdateAsync(Employee employee)
	{
		await employeeData.UpdateAsync(employee);
		return new GenericResponse
		{
			Status = true,
			Message = "Empleado actualizado conéxito."
		};
	}

	public async Task<GenericResponse> SuspendAsync(int user_id)
	{
		User user = await usersData.GetAsync(user_id);
		user.Status = 0;
		user.SuspendedOn = DateTime.Now;
		await usersData.UpdateAsync(user.Email, user);
		return new GenericResponse
		{
			Status = true,
			Message = "Empleado suspendido conéxito."
		};
	}

	public async Task<GenericResponse> ActivateAsync(int user_id)
	{
		User user = await usersData.GetAsync(user_id);
		user.Status = 1;
		user.SuspendedOn = null;
		await usersData.UpdateAsync(user.Email, user);
		return new GenericResponse
		{
			Status = true,
			Message = "Empleado activado conéxito."
		};
	}
}
