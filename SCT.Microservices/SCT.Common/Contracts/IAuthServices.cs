using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IAuthServices
{
	Task<GenericResponse> ChangePasswordAsync(string token, ChangePasswordRequest request);
	Task<GenericResponse> RestorePasswordAsync(string token, RestorePasswordRequest request);
    Task ExpireSessionsAsync();
	Task<bool> IsActiveSessionAsync(HttpContext context);
	Task<bool> IsActiveUserAsync(HttpContext context);
	Task<AuthenticateResponse> Login(AuthenticateRequest request);
    Task<AuthenticateResponse> LoginService(string serviceName);
    Task<AuthenticateResponse> LoginMigration();
	Task<GenericResponse> Logout(string token);
	Task<bool> ValidateAsync(HttpContext context);
	Task<AuthorizeResponse> AuthorizeAsync(AuthorizeRequest request);
	Task<GenericResponse> RequestAuthorizeAsync(RequestAuthorizeRequest request, string token);
    Task<GenericResponse<(int, string)>> ValidateAuthorizeAsync(HttpContext context, string mensaje);
    Task<GenericResponse<(int, string)>> ValidateRequestAuthorizeAsync(HttpContext context);
    (int, string) GetValidateRequestAuthorize(HttpContext httpContext);
}
