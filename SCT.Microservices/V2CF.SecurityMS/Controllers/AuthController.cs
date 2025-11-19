using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using SCT.SecurityMS.Models;
using System.Threading.Tasks;
using System.Linq;
using SCT.Common.Models;
using Microsoft.AspNetCore.Authorization;

namespace SCT.SecurityMS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly Services.AuthServices authServices;

        public AuthController(Services.IAuthServices _authServices)
        {
            authServices = (Services.AuthServices)_authServices;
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

            return Ok(response);
        }

        [HttpPost("validate")]
        public IActionResult ValidateAsync()
        {
            return Ok(new GenericResponse
            {
                Message = "",
                Status = true
            });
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
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var response = await authServices.ChangePasswordAsync(token, request);
            return Ok(response);
        }

        #endregion
    }
}
