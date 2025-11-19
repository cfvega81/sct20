using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;

namespace SCT.Common.Contracts;

public interface ISocioLogic
{
	Task<GenericResponse> ActivateAsync(int id, string token);

	GenericResponse<IEnumerable<Socio>> GetAll();

	Task<GenericResponse<Socio>> GetAsync(int id);

	Task<PaginatedResponse<SocioPaginated>> GetPaginatedAsync(PaginatedRequest request);

	Task<GenericResponse> RegisterAsync(Socio info, string token);

	Task<GenericResponse> SuspendAsync(int id, string token);

	Task<GenericResponse> UpdateAsync(Socio info, string token);

	Task<GenericResponse> ChangeRfcAsync(int id, CambiarRFCModel model, string token, (int, string) auth);

    Task<byte[]> Letter(int socioId, string basePath);

    Task LoadLetter(int socioId, IFormFile file, string token, string basePath);

	Task<GenericResponse> GetManyAsync(int[] ids);

	Task<GenericResponse<string>> LoadPartners(IFormFile file, string token, int authId, string basePath);

	Task<GenericResponse<Socio[]>> FindAsync(FindSocioModel request);
    Task<SocioTarea[]> GetTasks(int id);
    Task<byte[]> GetRFCsAsync(string webRootPath);
}
