using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System.Threading.Tasks;
using System.Linq;
using SCT.Common;
using Microsoft.AspNetCore.Cors;
using SCT.Logic.Utils;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PrinterController : ControllerBase
    {
        private readonly ILogger<PrinterController> logger;
        private readonly IPrinterLogic logic;
        private readonly AppSettings appSettings;
        private readonly IWebHostEnvironment environment;
        private readonly ISettingLogic setting;

        public PrinterController(ILogger<PrinterController> logger, ISettingLogic setting, IPrinterLogic logic, AppSettings appSettings, IWebHostEnvironment environment)
        {
            this.logger = logger;
            this.logic = logic;
            this.appSettings = appSettings;
            this.environment = environment;
            this.setting = setting;
        }

        [HttpPost("settings")]
        public async Task<IActionResult> GetSettingsAsync([FromBody]string hostname)
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (token == null)
            {
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = "No se detecto una sesión"
                });
            }

            var user_id = TokenUtils.GetUserId(token);

            var result = await setting.GetAsync($"print-settings-{user_id.ToString().PadLeft(4, '0')}-{hostname}");

            if (result == null)
            {
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = "No existe configuración de impresión."
                });
            }

            return Ok(result);
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateAsync(PrintRequest request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var result = await logic.GenerateAsync(request, token, environment.WebRootPath);
                if (result != null && result.Items.Where(e=>e.Buffer.Length == 0).Any())
                {
                    response = result.ToResponse("Uno o mas documentos no pudieron ser generados");
                    return Ok(response);
                }
                response = result.ToResponse("Los documentos fueron generados con exito");
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }
    }
}
