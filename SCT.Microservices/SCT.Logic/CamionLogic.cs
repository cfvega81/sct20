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

public class CamionLogic : ICamionLogic
{
	private readonly ISCTData data;

	public CamionLogic(ISCTData data)
	{
		this.data = data;
	}

	public GenericResponse<IEnumerable<Camion>> GetAll()
	{
		return new GenericResponse<IEnumerable<Camion>>
		{
			Data = data.ObtenerCamiones(),
			Message = "Camiones obtenidos.",
			Status = true
		};
	}

	public async Task<GenericResponse<Camion>> GetAsync(int id)
	{
		Camion employee = await (from e in data.ObtenerCamiones()
			where e.CamionId == id
			select e).FirstOrDefaultAsync();
		if (employee == null)
		{
			return (GenericResponse<Camion>)new GenericResponse
			{
				Status = false,
				Message = "Camion no encontrado."
			};
		}
		return new GenericResponse<Camion>
		{
			Status = true,
			Message = "Camion encontrado.",
			Data = employee
		};
	}

	public async Task<PaginatedResponse<CamionPaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		return await data.ObtenerCamionesPaginadosAsync(request);
	}

	public async Task<GenericResponse> RegisterAsync(Camion info, string token)
	{
		info.TokenCreate = token;
		await data.GuardarCamionAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Camion registrado con éxito."
		};
	}

	public async Task<GenericResponse> UpdateAsync(Camion info, string token)
	{
		info.LastTokenUpdate = token;
		await data.ActualizarCamionAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Camion actualizado con éxito."
		};
	}

	public async Task<GenericResponse> SuspendAsync(int id, string token)
	{
		Camion saved = await data.ObtenerCamionAsync(id);
		saved.Estatus = Estatus.Inactiva;
		saved.LastTokenUpdate = token;
		saved.SuspendedOn = DateTime.Now;
		await data.ActualizarCamionAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Camion suspendido con éxito."
		};
	}

	public async Task<GenericResponse> ActivateAsync(int id, string token)
	{
		Camion saved = await data.ObtenerCamionAsync(id);
		saved.Estatus = Estatus.Activa;
		saved.LastTokenUpdate = token;
		saved.SuspendedOn = null;
		await data.ActualizarCamionAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Camion activado con éxito."
		};
	}

	public async Task<GenericResponse<IList<Camion>>> GetUnassigned()
	{
		List<Camion> res = await data.ObtenerCamionesSinAsignar().ToListAsync();
		return new GenericResponse<IList<Camion>>
		{
			Data = res,
			Message = "Camiones sin asignar obtenidos",
			Status = true
		};
	}

	public async Task<GenericResponse<IList<Camion>>> GetAssigned(int id)
	{
		List<Camion> res = await data.ObtenerCamionesAsignados(id).ToListAsync();
        foreach (var truck in res)
        {
            await data.ObtenerDatosCamionAsync(truck);
            truck.Socios = null;
            truck.SociosCamiones = null;
        }
		return new GenericResponse<IList<Camion>>
		{
			Data = res,
			Message = "Camiones asignados obtenidos",
			Status = true
		};
	}

	public async Task<GenericResponse> SaveAsync(int socioId, SaveTruck[] camiones, string token)
	{
		int permisos = await data.ObtenerPermisosAsignadosPorSocio(socioId).CountAsync();
		if (camiones.Length > permisos)
		{
			return new GenericResponse
			{
				Status = false,
				Message = "No puede tener mas camiones que concesiones."
			};
		}
		await data.AsignarCamionesASocio(socioId, camiones);
		return new GenericResponse
		{
			Message = "Camiones asignados",
			Status = true
		};
	}
}
