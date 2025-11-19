using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Logic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LiquidacionesController : ControllerBase
    {
        private readonly ILogger<LiquidacionesController> logger;
        private readonly IWebHostEnvironment environment;
        private readonly ILiquidacionesLogic logic;
        private readonly IAuthServices authServices;

        public LiquidacionesController(ILogger<LiquidacionesController> logger, IWebHostEnvironment environment, ILiquidacionesLogic logic, IAuthServices authServices)
        {
            this.logger = logger;
            this.environment = environment;
            this.logic = logic;
            this.authServices = authServices;
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> GetAsync(int id)
        {
            logger.LogInformation("Inicia busqueda por id");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina busqueda por id- Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GetAsync(id);

            logger.LogInformation("Termina busqueda por id con éxito");

            return Ok(res);
        }


        [HttpPost("generate")]
        public async Task<IActionResult> GenerateAsync([FromBody] GenerarLiquidacionesRequest model)
        {
            logger.LogInformation("Inicia generación de liquidaciones");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina generación de liquidaciones - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerarAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina generación de liquidaciones con éxito");

            return Ok(res);
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> CancelarAsync([FromBody] CancelarLiquidacionRequest request)
        {
            logger.LogInformation("Inicia cancelación de liquidaciones");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina cancelación de liquidaciones - Modelo no válido");
                return BadRequest(ModelState);
            }

            var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
            if (!resAuth.Status)
                return Ok(resAuth);
            (int authId, string tokenAuth) = resAuth.Data;

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.CancelarAsync(request, token, tokenAuth, environment.WebRootPath);

            logger.LogInformation("Termina cancelación de liquidaciones con éxito");

            return Ok(res);
        }

        [HttpPost("search")]
        public async Task<IActionResult> SearchAsync([FromBody] BusquedaLiquidacionesRequest model)
        {
            logger.LogInformation("Inicia busqueda de liquidaciones");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina busqueda de liquidaciones - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.BusquedaAsync(model, token);

            logger.LogInformation("Termina busqueda de liquidaciones con éxito");

            return Ok(res);
        }

        [HttpPost("transfer/generate")]
        public async Task<IActionResult> GenerateTransferenciaAsync([FromBody] GenerarTransferenciaPolizaLiquidacionRequest model)
        {
            logger.LogInformation("Inicia generación de transferencia y poliza de pago");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina generación de transferencia y poliza de pago - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerateTransferAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina generación de transferencia y poliza de pago con éxito");

            return Ok(res);
        }

        [HttpPost("check/generate")]
        public async Task<IActionResult> GenerateChequeAsync([FromBody] GenerarChequePolizaLiquidacionRequest model)
        {
            logger.LogInformation("Inicia generación de cheque y poliza de pago");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina generación de cheque y poliza de pago - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerateCheckAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina generación de cheque y poliza de pago con éxito");

            return Ok(res);
        }

        [HttpPost("deliver")]
        public async Task<IActionResult> EntregarAsync([FromBody] EntregarPagoLiquidacionRequest model)
        {
            logger.LogInformation("Inicia registro de entrega de pago");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina registro de entrega de pago - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.DeliverPayAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina registro de entrega de pago con éxito");

            return Ok(res);
        }

        [HttpPost("registrar/viajes-nc")]
        public async Task<IActionResult> RegistrarViajesNCAsync([FromBody] RegistrarViajesNCRequest request)
        {
            GenericResponse response = null;
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var data = await logic.RegistrarViajesNCAsync(request, token);
                response = new GenericResponse<RegistrarViajesNCResponse>
                {
                    Status = true,
                    Data = data,
                    Message = "Se ha registrado la relación de viajes con notas de crédito"
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Registrar viajes por nc");
                response = new GenericResponse()
                {
                    Message = ex.Message,
                    Status = false
                };
            }

            return Ok(response);
        }
    }
}
