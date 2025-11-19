using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Utils;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices authServices;
        private readonly IRouteLogic routeLogic;
        private readonly ILogger<AuthController> logger;

        public AuthController(IAuthServices _authServices, IRouteLogic routeLogic, ILogger<AuthController> logger)
        {
            authServices = _authServices;
            this.routeLogic = routeLogic;
            this.logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] AuthenticateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new GenericResponse
                {
                    Message = "Usuario o contraseña no valido.",
                    Status = false
                });
            }

            var response = await authServices.Login(request);
            if (response == null)
            {
                return Ok(new GenericResponse
                {
                    Message = "Usuario o contraseña no valido.",
                    Status = false
                });
            }

            HttpContext.Response.Headers.Add("Refresh-Token", $"Bearer {response.Token}");

            Response.Cookies.Append("token", response.Token, WebUtilities.GetCookie(HttpContext));

            return Ok(new GenericResponse
            {
                Message = "Inicio de sesión exitoso",
                Status = true
            });
        }

        [HttpPost("authorize")]
        public async Task<IActionResult> AuthorizeAsync([FromBody] AuthorizeRequest request)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty( token ))
            {
                return Ok(new GenericResponse
                {
                    Message = "Acceso denegado.",
                    Status = false
                });
            }

            if (!ModelState.IsValid)
            {
                return Ok(new GenericResponse
                {
                    Message = "Usuario o contraseña no valido.",
                    Status = false
                });
            }

            request.Url = request.Url.Replace($"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}", "");

            var response = await authServices.AuthorizeAsync(request);
            if (response == null)
            {
                return Ok(new GenericResponse
                {
                    Message = "Usuario o contraseña no valido.",
                    Status = false
                });
            }

            return Ok(response);
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateAsync([FromBody]string route)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var res = await routeLogic.ValidateAccess(token, route);
            return Ok(new GenericResponse
            {
                Message = "",
                Status = res
            });
        }

        [HttpPost("request-authorize")]
        public async Task<IActionResult> RequestAuthorizeAsync([FromBody] RequestAuthorizeRequest request)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token))
            {
                return Ok(new GenericResponse
                {
                    Message = "Acceso denegado.",
                    Status = false
                });
            }
            request.Url = request.Url.Replace($"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}", "");
            var response = await authServices.RequestAuthorizeAsync(request, token);
            return Ok(response);
        }

        [HttpPost("is-active")]
        public async Task<bool> IsActive(CancellationToken cancellationToken)
        {
            return await authServices.IsActiveSessionAsync(HttpContext) && await authServices.IsActiveUserAsync(HttpContext);
        }

        #region Authenticated
        [HttpPost("logout")]
        public async Task<IActionResult> LogoutAsync()
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var response = await authServices.Logout(token);

            return Ok(response);
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] ChangePasswordRequest request)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var response = await authServices.ChangePasswordAsync(token, request);
            return Ok(response);
        }

        [HttpPost("restore-password")]
        public async Task<IActionResult> RestorePasswordAsync([FromBody] RestorePasswordRequest request)
        {
            try
            {
                var mensaje = "Se autoriza la restauración de la contraseña.";
                var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
                if (!resAuth.Status)
                    return Ok(resAuth);

                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var response = await authServices.RestorePasswordAsync(token, request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al restaurar password");
                return Ok(ex.ToResponse());
            }
        }

        [HttpPost("get-permissions")]
        public async Task<IActionResult> GetPermissionsAsync([FromBody]int user_id)
        {
            var res = await routeLogic.GetAsync(user_id);
            return Ok(res);
        }

        #endregion
    }
}
