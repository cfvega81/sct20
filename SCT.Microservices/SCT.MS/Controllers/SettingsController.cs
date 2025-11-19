using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models.Settings;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Hosting;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ILogger<SettingsController> _logger;
        private readonly ISettingLogic logic;
        private readonly IWebHostEnvironment environment;
        private readonly IAuthServices authServices;

        public SettingsController(ILogger<SettingsController> logger, ISettingLogic _logic, IWebHostEnvironment environment, IAuthServices authServices)
        {
            _logger = logger;
            logic = _logic;
            this.environment = environment;
            this.authServices = authServices;
        }

        [HttpPost("get")]
        public async Task<IActionResult> GetAsync([FromBody]string name)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GetOrInitAsync(name, token, environment.WebRootPath);
            return Ok(res);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody]SettingModel model)
        {
            var omodel = SettingFactory.GetModel(model.Name, model.Data);
            TryValidateModel(omodel);
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    new ValidationProblemDetails(ModelState)
                    {
                        Title = "Una o mas propiedades no cumplen los requisitos de validación",
                        Status = 400
                    });
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var res = await logic.UpdateAsync(model.Name, token, model.Data);
            return Ok(res);
        }

        [HttpPost("update/email")]
        public async Task<IActionResult> UpdateEmailAsync([FromBody] SettingModel model)
        {
            var omodel = SettingFactory.GetModel(model.Name, model.Data);
            TryValidateModel(omodel);
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    new ValidationProblemDetails(ModelState)
                    {
                        Title = "Una o mas propiedades no cumplen los requisitos de validación",
                        Status = 400
                    });
            }

            var mensaje = "Se autoriza la actualización de correo electrónico.";
            var resAuth = await authServices.ValidateAuthorizeAsync(HttpContext, mensaje);
            if (!resAuth.Status)
                return Ok(resAuth);

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.UpdateEmailAsync(model.Name, token, resAuth.Data, omodel);
            return Ok(res);
        }


    }
}
