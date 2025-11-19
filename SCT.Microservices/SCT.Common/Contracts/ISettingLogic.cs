using System.Threading.Tasks;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Common.Contracts;

public interface ISettingLogic
{
	Task<NCModel> ObtenerNC(bool initialize = false, string basePath = "");

    Task<ContableModel> ObtenerContable(bool initialize = false, string basePath = "");
    
    Task<CancelationModel> ObtenerCancelation(string version, bool initialize = false, string basePath = "");

	Task<GeneralesModel> ObtenerGenerales(bool initialize = false, string basePath = "");

	Task<KeyPassFEModel> ObtenerKeyPassFE(bool initialize = false, string basePath = "");

	Task<GenericResponse> GetOrInitAsync(string name, string token, string basePath);

	Task<GenericResponse> UpdateAsync(string name, string token, dynamic data);

	Task<GenericResponse> UpdateEmailAsync(string name, string token, (int, string) auth, EmailConfigModel data);

	Task<GenericResponse> SaveAsync(string name, string token, dynamic data);

	Task<GenericResponse> GetAsync(string name);
}
