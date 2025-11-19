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

public class ClienteLogic : IClienteLogic
{
	private readonly IClienteData data;

	public ClienteLogic(IClienteData data)
	{
		this.data = data;
	}

	public GenericResponse<IEnumerable<Cliente>> GetAll()
	{
		return new GenericResponse<IEnumerable<Cliente>>
		{
			Data = data.GetAll(),
			Message = "Clientes obtenidos.",
			Status = true
		};
	}

	public async Task<GenericResponse<Cliente>> GetAsync(int id)
	{
		Cliente cliente = await (from e in data.GetAll()
			where e.ClienteId == id
			select e).FirstOrDefaultAsync();
		if (cliente == null)
		{
			return (GenericResponse<Cliente>)new GenericResponse
			{
				Status = false,
				Message = "Cliente no encontrado."
			};
		}
		return new GenericResponse<Cliente>
		{
			Status = true,
			Message = "Cliente encontrado.",
			Data = cliente
		};
	}

	public async Task<PaginatedResponse<ClientePaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		return await data.GetPaginatedAsync(request);
	}

	public async Task<GenericResponse> RegisterAsync(Cliente info, string token)
	{
		info.CreatedOn = DateTime.Now;
		info.Estatus = Estatus.Activa;
		info.TokenCreate = token;
		await data.RegisterAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Cliente registrado conéxito."
		};
	}

	public async Task<GenericResponse> UpdateAsync(Cliente info, string token)
	{
		info.LastUpdateOn = DateTime.Now;
		info.LastTokenUpdate = token;
		await data.UpdateAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "Cliente actualizado conéxito."
		};
	}

	public async Task<GenericResponse> SuspendAsync(int id, string token)
	{
		Cliente saved = await data.GetAsync(id);
		saved.Estatus = Estatus.Inactiva;
		saved.SuspendedOn = DateTime.Now;
		saved.LastUpdateOn = DateTime.Now;
		saved.LastTokenUpdate = token;
		await data.UpdateAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Cliente suspendido conéxito."
		};
	}

	public async Task<GenericResponse> ActivateAsync(int id)
	{
		Cliente saved = await data.GetAsync(id);
		saved.Estatus = Estatus.Activa;
		saved.SuspendedOn = null;
		await data.UpdateAsync(saved);
		return new GenericResponse
		{
			Status = true,
			Message = "Cliente activado conéxito."
		};
	}

	public async Task<GenericResponse> ChangeRfcAsync(int id, CambiarRFCModel model, string token, (int, string) auth)
	{
		if (string.Compare(model.NuevoRfc, model.ConfirmarRfc, ignoreCase: true) != 0)
		{
			return new GenericResponse
			{
				Status = false,
				Message = "El nuevo R.F.C. no coincide en su confirmación, favor de validar."
			};
		}
		if (await (from e in data.GetAll()
			where e.Rfc == model.NuevoRfc
			select e).AnyAsync())
		{
			return new GenericResponse
			{
				Status = false,
				Message = "Ya se encuentra un cliente con el R.F.C. " + model.NuevoRfc + "."
			};
		}
		Cliente info = await (from e in data.GetAll()
			where e.Rfc == model.Rfc
			select e).FirstOrDefaultAsync();
		if (info == null)
		{
			return new GenericResponse
			{
				Status = false,
				Message = "No se encontró al cliente con el R.F.C. " + model.Rfc + "."
			};
		}
		if (info.ClienteId != id)
		{
			return new GenericResponse
			{
				Status = false,
				Message = "El cliente con el R.F.C. " + model.Rfc + " no coincide con el Id especificado."
			};
		}
		info.LastUpdateOn = DateTime.Now;
		info.LastTokenUpdate = token;
		info.Rfc = model.NuevoRfc;
		await data.UpdateAsync(info);
		return new GenericResponse
		{
			Status = true,
			Message = "R.F.C. de cliente actualizado conéxito."
		};
	}
}
