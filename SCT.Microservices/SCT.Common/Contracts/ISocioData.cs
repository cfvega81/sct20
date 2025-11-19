using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ISocioData : IData
{
	IQueryable<Socio> GetAll();

	IQueryable<Socio> GetPredicate(Expression<Func<Socio, bool>> expression);

	Task<Socio> GetAsync(int id);

	Task<PaginatedResponse<SocioPaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task RegisterAsync(Socio info);

	Task UpdateAsync(Socio info);

	IQueryable<CamionSocioModel> ObtenerSociosCamiones();
}
