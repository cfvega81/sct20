using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Common.Contracts;

public interface IFELogic
{
	Task<bool> LoadGeneralCatalogs(IFormFile file, string ver, string token, string basePath);

	Task<bool> LoadPorteCatalogs(IFormFile file, string ver, string token, string basePath);

	Task<bool> LoadProductsCatalog(IFormFile file, string ver, string token, string basePath);

	Task<bool> LoadPorteProductsCatalog(IFormFile file, string ver, string token, string basePath);

	Task<PaginatedResponse<JsonDocument>> GetPaginatedAsync<TEntity>(string type, string ver, string stype, PaginatedRequest request) where TEntity : class;

	Task<dynamic> GetAsync(string type, string ver, string stype, string code);

	Task<dynamic> GetAllAsync(string type, string ver, string stype, string prop, string code);

	Task<bool> LoadFileCer(IFormFile file, string token, (int, string) auth, string webRootPath);

	Task<bool> LoadFileKey(IFormFile file, string token, (int, string) auth, string webRootPath);

	Task<bool> LoadFilePfx(IFormFile file, string token, (int, string) auth, string webRootPath);

	Task<GenericResponse> ChangeKeyPassword(SetPasswordRequest request, string token, (int, string) auth, string webRootPath);

	Task<GenericResponse> GuardarConfigComprobanteAsync(ConfiguracionComprobanteModel model, string token, string webRootPath);

	Task<GenericResponse> ObtenerConfigComprobante(string name);

	Task<GenericResponse> ObtenerConfigFE();

	Task<GenericResponse> GuardarConfigFEAsync(KeyPassFEModel model, string token, (int, string) auth, string webRootPath);
}
