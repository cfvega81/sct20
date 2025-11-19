using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Logic.Utils;

namespace SCT.Logic;

public class RouteLogic : IRouteLogic
{
	private readonly IRoutesData routesData;

	public RouteLogic(IRoutesData routesData)
	{
		this.routesData = routesData;
	}

	public async Task<GenericResponse<IEnumerable<Route>>> GetAllAsync()
	{
		List<Route> res = await routesData.GetAllAsync().ToListAsync();
		return new GenericResponse<IEnumerable<Route>>
		{
			Data = res,
			Status = true,
			Message = "Permisos obtenidos."
		};
	}

	public async Task<GenericResponse<IEnumerable<Route>>> GetAsync(int user_id)
	{
		List<Route> res = await routesData.GetAsync(user_id).ToListAsync();
		return new GenericResponse<IEnumerable<Route>>
		{
			Status = true,
			Data = res.Distinct(),
			Message = "Permisos obtenidos."
		};
	}

	public async Task<GenericResponse<Route>> GetAsync(string path)
	{
		Route res = await routesData.GetAsync(path);
		return new GenericResponse<Route>
		{
			Data = res,
			Message = "Permiso obtenido",
			Status = true
		};
	}

	public async Task<GenericResponse<Access>> GetAccessAsync(string path)
	{
		Access res = await routesData.GetAccessAsync(path);
		return new GenericResponse<Access>
		{
			Data = res,
			Message = "Permiso obtenido",
			Status = true
		};
	}

	public async Task<bool> UserHasAsync(int route_id, int user_id)
	{
		return await routesData.UserHasAsync(route_id, user_id);
	}

	public async Task<bool> UserHasAccessAsync(int access_id, int user_id)
	{
		return await routesData.UserHasAccessAsync(access_id, user_id);
	}

	public async Task<bool> ValidateAccess(string token, string path)
	{
		string[] base_paths = new string[2] { "", "/" };
		if (path.StartsWith("/"))
		{
			path = path.Substring(1);
		}
		if (base_paths.Contains(path))
		{
			path = ":empty:";
		}
		bool res = false;
		int user_id = TokenUtils.GetUserId(token);
		Access access = await routesData.GetAccessAsync(path);
		if (access == null && path.Split('/').Length != 0)
		{
			access = recorrerAccesos(accesses: (await (from e in routesData.GetAllAccessAsync()
				where e.Name.Contains(":")
				select e).ToListAsync()).Where((Access e) => e.Name.Split('/').Length == path.Split('/').Length).ToList(), path: path);
		}
		if (access != null)
		{
			res = await routesData.UserHasAccessAsync(access.AccessId, user_id);
		}
		return res;
		static Access recorrerAccesos(string path, List<Access> accesses)
		{
			foreach (Access _access in accesses)
			{
				Stack<string> stack2 = new Stack<string>(_access.Name.Split('/'));
				if (validarAccesoRuta(path, stack2))
				{
					return _access;
				}
			}
			return null;
		}
		static bool validarAccesoRuta(string path, Stack<string> stack)
		{
			Stack<string> paths = new Stack<string>(path.Split('/'));
			while (stack.Count > 0)
			{
				string pt = paths.Pop();
				string st = stack.Pop();
				if (st != pt && !st.StartsWith(':'))
				{
					return false;
				}
			}
			return true;
		}
	}
}
