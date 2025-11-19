using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Npgsql.TypeHandlers;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ComprobantesController : ControllerBase
    {
        private readonly ILogger<ComprobantesController> logger;
        private readonly IComprobanteLogic logic;
        private readonly IWebHostEnvironment environment;
        private readonly IAuthServices authServices;

        public ComprobantesController(ILogger<ComprobantesController> logger, IComprobanteLogic logic, IWebHostEnvironment environment, IAuthServices authServices)
        {
            this.logger = logger;
            this.logic = logic;
            this.environment = environment;
            this.authServices = authServices;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateAsync([FromBody]GenerarComprobanteModel model)
        {
            logger.LogInformation("Inicia facturación");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina facturación - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerarAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina facturación con éxito");

            return Ok(res);
        }

        [HttpPost("generate/consignment-note")]
        public async Task<IActionResult> GenerateConsignmentNoteAsync([FromBody] GenerarCartaPorteModel model)
        {
            logger.LogInformation("Inicia facturación con carta porte");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina facturación con carta porte - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerarCartaPorteAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina facturación con carta porte con éxito");
            return Ok(res);
        }

        [HttpPost("generate/credit-note")]
        public async Task<IActionResult> GenerateCreditNote([FromBody] GenerarNotaCreditoModel model)
        {
            logger.LogInformation("Inicia la generación de nota de crédito");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Termina la generación de nota de crédito - Modelo no válido");
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerarNotaCreditoAsync(model, token, environment.WebRootPath);

            logger.LogInformation("Termina la generación de nota de crédito con éxito");
            return Ok(res);
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("export")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> ExportAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.ExportAsync(request);
            return Ok(res);
        }

        [HttpPost("{uuid:guid}/detail")]
        public async Task<IActionResult> GetDetail(Guid uuid)
        {
            var res = await logic.GetDetailAsync(uuid);
            return Ok(res);
        }

        [HttpPost("{uuid:guid}/pays")]
        public async Task<IActionResult> GetPaysAsync(Guid uuid)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await logic.ObtenerPagosComprobanteAsync(uuid, token);
                response = res.ToResponse("Se obtuvo el comprobante con sus pagos");
            }
            catch (System.Exception ex)
            {
                response = ex.ToResponse();
            }
            return Ok(response);
        }

        [HttpPost("cancel")]
        public async Task<IActionResult> CancelAsync([FromBody]CancelarComprobanteModel model)
        {
            logger.LogInformation("Cancelación de comprobante");
            if (!ModelState.IsValid)
            {
                logger.LogWarning("Cancelación de comprobante - Modelo no válido");
                return BadRequest(ModelState);
            }

            var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
            if (!resAuth.Status)
                return Ok(resAuth);
            (int authId, string tokenAuth) = resAuth.Data;

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.CancelarAsync(model, token, (authId, tokenAuth), environment.WebRootPath);

            logger.LogInformation("Termina Cancelación de comprobante");

            return Ok(res);
        }

        [HttpPost("cancel/retry/{uuid:guid}")]
        public async Task<IActionResult> CancelRetryAsync(Guid uuid)
        {
            logger.LogInformation($"Reintentar cancelación de comprobante {uuid}.");
            GenericResponse response = null;

            try
            {
                response = await logic.RetryCancel(uuid);

                logger.LogInformation($"Reintentar cancelación de comprobante {uuid} finalizada.");
            }
            catch (Exception ex)
            {
                logger.LogError($"Error al reintentar la cancelacion de comprobante {uuid}.", ex);
                response = ex.ToResponse();
            }

            return Ok(response);
        }

        [HttpPost("paginated/canceled")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedCanceledAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedCanceladasAsync(request);
            return Ok(res);
        }

        [HttpPost("paginated/credit-notes")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedNCAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedNCAsync(request);
            return Ok(res);
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendAsync(Guid[] uuids)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await logic.EnviarComprobantes(uuids, token, environment.WebRootPath);
                response = new GenericResponse
                {
                    Message = "Comprobantes enviados con éxito",
                    Status = res
                };
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("buscar")]
        public async Task<IActionResult> BuscarAsync(BuscarComprobanteRequest request)
        {
            GenericResponse response = null;
            try
            {
                logger.LogInformation("Buscar comprobantes");
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var res = await logic.BuscarAsync(request, token);
                response = new GenericResponse<BuscarComprobanteResponse[]>
                {
                    Data = res,
                    Message = $"Se obtuvieron {res.Length} registros.",
                    Status = true
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Buscar comprobantes");
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }

            return Ok(response);
        }

        [HttpPost("buscar/nc")]
        public async Task<IActionResult> BuscarNCAsync(BuscarNCRequest request)
        {
            GenericResponse response = null;
            try
            {
                logger.LogInformation($"Buscar notas de credito");
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(' ').Last();
                var res = await logic.BuscarNCAsync(request, token);
                response = new GenericResponse<BuscarNCResponse[]>
                {
                    Data = res,
                    Message = $"Se obtuvieron {res.Length} registros.",
                    Status = true
                };
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Buscar notas de credito");
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }

            return Ok(response);
        }

        [HttpPost("pagar")]
        public async Task<IActionResult> PagarAsync(PagarComprobanteModel model)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                for (int i = 0; i < model.Distribuciones.Length; i++)
                {
                    var dist = model.Distribuciones[i];
                    if (dist.FechaPago.Kind == DateTimeKind.Utc)
                    {
                        dist.FechaPago = dist.FechaPago.ToLocalTime();
                    }
                }
                var result = await logic.PagarAsync(model, token, environment.WebRootPath);
                response = result.ToResponse();
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("cancelar/pagos")]
        public async Task<IActionResult> CancelarPagosAsync([FromBody] CancelarComprobanteModel model)
        {
            try
            {
                logger.LogInformation("Cancelación de comprobante de pago");
                if (!ModelState.IsValid)
                {
                    logger.LogWarning("Cancelación de comprobante de pago - Modelo no válido");
                    return BadRequest(ModelState);
                }

                var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
                if (!resAuth.Status)
                    return Ok(resAuth);
                (int authId, string tokenAuth) = resAuth.Data;

                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                var res = await logic.CancelarPagoAsync(model, token, (authId, tokenAuth), environment.WebRootPath);

                logger.LogInformation("Termina Cancelación de comprobante de pago");
                return Ok(res);
            }
            catch (Exception ex)
            {
                logger.LogError("Falla Cancelación de comprobante de pago", ex);
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("monitor-cancelaciones")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> MonitorCancelaciones([FromForm] PaginatedRequest request)
        {
            try
            {
                logger.LogInformation("Obtener Monitor de Cancelaciones");

                var response = await logic.ObtenerMonitorCancelacion(request);

                logger.LogInformation("Monitor de Cancelaciones obtenido con éxito");

                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fallo al obtener monitor de cancelaciones");

                return BadRequest(ex.Message);
            }
        }

        [HttpPost("monitor-cancelaciones/{uuid:guid}")]
        public async Task<IActionResult> MonitorCancelacionesDetalle(Guid uuid)
        {
            try
            {
                logger.LogInformation($"Obtener Monitor de Cancelaciones para {uuid}");

                var response = await logic.ObtenerMonitorCancelacionDetalle(uuid);

                if (response == null)
                {
                    return Ok("No hay información para mostrar".ToResponse());
                }

                logger.LogInformation($"Monitor de Cancelaciones para {uuid} obtenido con éxito");

                return Ok(response.ToResponse());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fallo al obtener monitor de cancelaciones para {uuid}", uuid);

                return BadRequest(ex.ToResponse());
            }
        }

        [HttpPost("link-travel")]
        public async Task<IActionResult> RelacionarViaje(RelacionarViajeRequest model)
        {
            try
            {
                logger.LogInformation($"Inicia relación de viaje a comprobante");

                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                var res = await logic.RelacionarViaje(model, token);

                logger.LogInformation($"Finaliza relación de viaje a comprobante");
                return Ok(res.ToResponse());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fallo al relacionar el viaje al comprobante");

                return BadRequest(ex.ToResponse());
            }
        }

    }
}
