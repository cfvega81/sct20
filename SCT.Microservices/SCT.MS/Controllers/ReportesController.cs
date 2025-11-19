using Google.Apis.Logging;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportesController : ControllerBase
    {
        private readonly ILogger<ReportesController> logger;
        private readonly IReporteLogic logic;
        private readonly IWebHostEnvironment environment;
        private readonly string header = $"Consume Api Started => {nameof(ReportesController)}.";
        public ReportesController(
            ILogger<ReportesController> logger,
            IReporteLogic logic,
            IWebHostEnvironment environment)
        {
            this.logger = logger;
            this.logic = logic;
            this.environment = environment;
        }

        [HttpPost("relacion-cuotas-pendientes-por-pagar")]
        public async Task<IActionResult> RelacionCuotasPendientesPorPagar(RelacionCuotasPendientesPorPagarRequest request)
        {
            var subHeader = $"{header}.{nameof(RelacionCuotasPendientesPorPagar)}";
            try
            {
                logger.LogInformation($"{subHeader} => Start");

                var token = HttpContext.Request.Headers[Constants.Headers.Authorization].FirstOrDefault();
                var version = HttpContext.Request.Headers[Constants.Headers.Version].FirstOrDefault();
                if (token == null || version == null)
                {
                    return Unauthorized();
                }

                var response = await logic.GenerarRelacionCuotasNoPagadas(request, token, version);

                logger.LogInformation($"{subHeader} => End");

                if (response == null) { 
                    return NoContent();
                }

                return Ok(response);
            }
            catch (System.Exception ex)
            {
                logger.LogError($"{subHeader} => {ex}");
                throw;
            }
        }

        [HttpPost("ingreso-por-manejo-de-cuenta")]
        public async Task<IActionResult> IngresosPorManejoDeCuenta(IngresoPorManejoDeCuentaRequest request)
        {
            var subHeader = $"{header}.{nameof(IngresosPorManejoDeCuenta)}";
            try
            {
                logger.LogInformation($"{subHeader} => Start");
                var token = HttpContext.Request.Headers[Constants.Headers.Authorization].FirstOrDefault();
                var version = HttpContext.Request.Headers[Constants.Headers.Version].FirstOrDefault();
                if (token == null || version == null)
                {
                    return Unauthorized();
                }

                var response = await logic.GenerarIngresosPorManejoDeCuenta(request, token, version);   

                logger.LogInformation($"{subHeader} => End");

                if (response == null)
                {
                    return NoContent();
                }

                return Ok();
            }
            catch (System.Exception ex)
            {
                logger.LogError($"{subHeader} => {ex}");
                throw;
            }
        }
    }
}
