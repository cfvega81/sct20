using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.EmployeeMS.Logic
{
    public interface IEmployeeLogic
    {
        IEnumerable<Employee> GetAll();
        Task<GenericResponse<Employee>> GetAsync(int user_id);
        Task<PaginatedResponse<EmployeePaginated>> GetPaginatedAsync(PaginatedRequest request);
    }

    public class EmployeeLogic : IEmployeeLogic
    {
        private readonly EmployeeData employeeData;
        private readonly UsersData usersData;

        public EmployeeLogic(IEmployeeData _employeeData, IUsersData _usersData)
        {
            employeeData = (EmployeeData)_employeeData;
            usersData = (UsersData)_usersData;
        }

        public IEnumerable<Employee> GetAll()
        {
            return employeeData.GetAll();
        }

        public async Task<GenericResponse<Employee>> GetAsync(int user_id)
        {
            var employee = await employeeData.GetAll().Where(e => e.User_Id == user_id).FirstOrDefaultAsync();
            if (employee == null) return (GenericResponse<Employee>)new GenericResponse
            {
                Status = false,
                Message = "Empleado no encontrado."
            };

            employee.User = await usersData.GetAsync(user_id);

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
            return new GenericResponse<Employee>
            {
                Status = true,
                Message = "Empleado encontrado.",
                Data = await employeeData.GetByEmailAsync(email)
            };
        }

        public async Task<GenericResponse> RegisterAsync(Employee employee)
        {
            await employeeData.RegisterAsync(employee);
            return new GenericResponse
            {
                Status = true,
                Message = "Empleado registrado con éxito."
            };
        }

        public async Task<GenericResponse> UpdateAsync(Employee employee)
        {
            await employeeData.UpdateAsync(employee);
            return new GenericResponse
            {
                Status = true,
                Message = "Empleado actualizado con éxito."
            };
        }

        public async Task<GenericResponse> SuspendAsync(int user_id)
        {
            var user = await usersData.GetAsync(user_id);
            user.Status = 0;
            user.Suspended_On = DateTime.Now;

            await usersData.UpdateAsync(user.Email, user);
            return new GenericResponse
            {
                Status = true,
                Message = "Empleado suspendido con éxito."
            };
        }

        public async Task<GenericResponse> ActivateAsync(int user_id)
        {
            var user = await usersData.GetAsync(user_id);
            user.Status = 1;
            user.Suspended_On = null;

            await usersData.UpdateAsync(user.Email, user);
            return new GenericResponse
            {
                Status = true,
                Message = "Empleado activado con éxito."
            };
        }
    }
}
