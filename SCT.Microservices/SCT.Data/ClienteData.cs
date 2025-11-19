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

public class ClienteData : BaseData, IClienteData, IData
{
	public ClienteData(IConfiguration config)
		: base(config)
	{
	}

	public IQueryable<Cliente> GetAll()
	{
		return dc.Clientes;
	}

	public async Task<Cliente> GetAsync(int id)
	{
		return await dc.Clientes.Where((Cliente e) => e.ClienteId == id).FirstOrDefaultAsync();
	}

	public async Task<PaginatedResponse<ClientePaginated>> GetPaginatedAsync(PaginatedRequest request)
	{
		IQueryable<Cliente> q = dc.Clientes.Where((Cliente e) => true);
		Dictionary<string, string> aliases = new Dictionary<string, string>
		{
			{ "telefono", null },
			{ "rfc", null },
			{ "atencion", null },
			{ "razonSocial", null }
		};
		Dictionary<string, string> operators = new Dictionary<string, string>
		{
			{ "telefono", "like" },
			{ "rfc", "like" },
			{ "atencion", "like" },
			{ "razonSocial", "like" }
		};
		return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (Cliente e) => new ClientePaginated
		{
			Telefono = e.Telefono,
			Rfc = e.Rfc,
			Atencion = e.Atencion,
			RazonSocial = e.RazonSocial,
			ClienteId = e.ClienteId,
			CreateOn = e.CreatedOn,
			Status = e.Estatus
		});
	}

	public async Task RegisterAsync(Cliente info)
	{
		dc.Clientes.Add(info);
		await dc.SaveChangesAsync();
	}

	public async Task UpdateAsync(Cliente info)
	{
		dc.ChangeTracker.AutoDetectChangesEnabled = true;
		Cliente _saved = await dc.Clientes.FindAsync(info.ClienteId);
		info.TokenCreate = _saved.TokenCreate;
		dc.Entry(_saved).CurrentValues.SetValues(info);
		await dc.SaveChangesAsync();
		dc.ChangeTracker.AutoDetectChangesEnabled = false;
	}
}
