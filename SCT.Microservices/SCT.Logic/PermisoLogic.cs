using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;

namespace SCT.Logic;

public class PermisoLogic : IPermisoLogic
{
    private readonly ILogger<PermisoLogic> logger;
	private readonly ISCTData data;

	public PermisoLogic(ILogger<PermisoLogic> logger, ISCTData data)
	{
		this.data = data;
        this.logger = logger;
	}

	public GenericResponse<IEnumerable<Permiso>> GetAll()
	{
		return new GenericResponse<IEnumerable<Permiso>>
		{
			Data = data.ObtenerPermisos(),
			Message = "Concesión obtenidas.",
			Status = true
		};
	}

	public async Task<GenericResponse<Permiso>> GetAsync(int id)
	{
		Permiso employee = await (from e in data.ObtenerPermisos()
			where e.PermisoId == id
			select e).FirstOrDefaultAsync();
		if (employee == null)
		{
			return (GenericResponse<Permiso>)new GenericResponse
			{
				Status = false,
				Message = "Concesión no encontrada."
			};
		}
		return new GenericResponse<Permiso>
		{
			Status = true,
			Message = "Concesión encontrada.",
			Data = employee
		};
	}

	public async Task<PaginatedResponse<PermisoPaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		return await data.ObtenerPermisosPaginadosAsync(request);
	}

	public async Task<GenericResponse> RegisterAsync(Permiso info, string token, int authId)
	{
		info.TokenCreate = token;
        info.AuthorizationId = authId;
		await data.GuardarPermisoAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Concesión registrada conéxito."
		};
	}

	public async Task<GenericResponse> UpdateAsync(Permiso info, string token, int authId)
	{
		info.LastTokenUpdate = token;
        info.AuthorizationId = authId;
        await data.ActualizarPermisoAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Concesión actualizada conéxito."
		};
	}

	public async Task<GenericResponse> SuspendAsync(int id, string token, int authId)
	{
		Permiso saved = await data.ObtenerPermisoAsync(id);
		saved.Estatus = Estatus.Inactiva;
        saved.AuthorizationId = authId;
        saved.LastTokenUpdate = token;
		saved.SuspendedOn = DateTime.Now;
		await data.ActualizarPermisoAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Concesión suspendida conéxito."
		};
	}

	public async Task<GenericResponse> ActivateAsync(int id, string token, int authId)
	{
		Permiso saved = await data.ObtenerPermisoAsync(id);
		saved.Estatus = Estatus.Activa;
        saved.AuthorizationId = authId;
        saved.LastTokenUpdate = token;
		saved.SuspendedOn = null;
		await data.ActualizarPermisoAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Concesión activada conéxito."
		};
	}

	public async Task<GenericResponse<IList<Permiso>>> GetUnassigned()
	{
		List<Permiso> res = await data.ObtenerPermisosSinAsignar().ToListAsync();
		return new GenericResponse<IList<Permiso>>
		{
			Data = res,
			Message = "Concesiones sin asignar obtenidas",
			Status = true
		};
	}

    public async Task<GenericResponse<IList<Permiso>>> GetUntrucked(int id)
    {
        var q1 = from p in data.Query<SocioPermiso>()
                where p.SocioId == id
                select p.Permiso;

        var permisosSocio = await q1.Select(p => p.PermisoId).ToListAsync();

        var q2 = from p in q1
                 join j in data.Query<PermisoCamion>() on p.PermisoId equals j.PermisoId into grupo
                 from g in grupo.DefaultIfEmpty()
                 where g == null || (g != null && !permisosSocio.Contains(g.PermisoId))
                 select p;

        var res = await q2.ToListAsync();

        return new GenericResponse<IList<Permiso>>
        {
            Data = res,
            Message = "Concesiones sin camiones asignados",
            Status = true
        };
    }
    
    public async Task<GenericResponse<IList<Permiso>>> GetAssigned(int id)
	{
		List<Permiso> res = await data.ObtenerPermisosAsignadosPorSocio(id).ToListAsync();
		return new GenericResponse<IList<Permiso>>
		{
			Data = res,
			Message = "Concesiones asignadas obtenidas",
			Status = true
		};
	}

	public async Task<GenericResponse> SaveAsync(int socioId, int[] permisos, string token, (int, string) auth)
	{
		if (await data.ObtenerCamionesAsignados(socioId).CountAsync() > permisos.Length)
		{
			return new GenericResponse
			{
				Status = false,
				Message = "Necesita desasignar camiones para poder desasignar concesiones."
			};
		}

		await data.GuardarPermisosAsignadosASocioAsync(socioId, permisos, token, auth.Item1);
		return new GenericResponse
		{
			Message = "Concesiones asignadas",
			Status = true
		};
	}

	public async Task<GenericResponse> GetManyAsync(int[] ids)
	{
        var lids = ids.ToList();
		Permiso[] res = await (from e in data.ObtenerPermisos()
			where lids.Contains(e.PermisoId)
			select e).ToArrayAsync();
		return new GenericResponse<Permiso[]>
		{
			Data = res,
			Status = true,
			Message = "Permisos obtenidos"
		};
	}

    public async Task<GenericResponse> FindAsync(FindPermisoModel request)
    {
        try
        {
            var q = data.ObtenerPermisoSocioCamion();

            if (!string.IsNullOrWhiteSpace(request.Numero))
            {
                q = q.Where(x => x.Numero.ToLower().Contains(request.Numero.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(request.RazonSocial))
            {
                q = q.Where(x => x.RazonSocial.ToLower().Contains(request.RazonSocial.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(request.NumeroCamion))
            {
                q = q.Where(x => x.NumeroCamion.ToLower().Contains(request.NumeroCamion.ToLower()));
            }
            var genericResponse = new GenericResponse<PermisoSocioCamionModel[]>();
            genericResponse.Status = true;
            genericResponse.Data = await q.ToArrayAsync();
            genericResponse.Message = $"Se obtuvieron {genericResponse.Data.Length} registros";
            return genericResponse;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Errro");
            var genericResponse = new GenericResponse();
            genericResponse.Status = false;
            genericResponse.Message = ex.Message;
            return genericResponse;
        }
    }
}
