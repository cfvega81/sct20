using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using SCT.Common.Mappings;
using SCT.Common;
using Microsoft.AspNetCore.Cors;
using SCT.Common.Models.Operations;
using SCT.Common.Entities;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ViajesController : ControllerBase
    {
        private readonly ILogger<ViajesController> logger;
        private readonly IViajeLogic logic;
        private readonly AppSettings appSettings;
        private readonly IWebHostEnvironment environment;

        public ViajesController(ILogger<ViajesController> logger, IViajeLogic logic, AppSettings appSettings, IWebHostEnvironment environment)
        {
            this.logger = logger;
            this.logic = logic;
            this.appSettings = appSettings;
            this.environment = environment;
        }

        #region Contrarecibos
        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("registrar/contrarecibo")]
        public async Task<IActionResult> RegistrarContrareciboAsync(RegistrarContraReciboViajeRequest model)
        {
            GenericResponse response;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var entity = model.Map();
                var result = await logic.RegistrarContraRecibo(entity, token);
                response = new GenericResponse<dynamic>
                {
                    Data = new { Folio = result.Folio, Serie = result.Serie, Id = result.ContrareciboViajeId },
                    Message = "Ok",
                    Status = true
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Ocurrio un error al generar contrarecibo de viaje");
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("editar/contrarecibo/{id}")]
        public async Task<IActionResult> EditarContrareciboAsync(int id, [FromBody] EditarContraReciboViajeRequest model)
        {
            GenericResponse response;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var entity = model.Map();
                var result = await logic.EditarContraRecibo(entity, token);
                response = new GenericResponse<dynamic>
                {
                    Data = new { Folio = result.Folio, Serie = result.Serie, Id = result.ContrareciboViajeId },
                    Message = "Contrarecibo actualizado con éxito.",
                    Status = true
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Ocurrio un error al actualizar el contrarecibo de viaje");
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("cancelar/contrarecibo/{id}")]
        public async Task<IActionResult> CancelarContrareciboAsync(int id, [FromBody] CancelarContraReciboViajeRequest model)
        {
            GenericResponse response;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                await logic.CancelarContraRecibo(model, token);
                response = new GenericResponse
                {
                    Message = "Contrarecibo cancelado con éxito.",
                    Status = true
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Ocurrio un error al cancelar el contrarecibo de viaje");
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("find")]
        public async Task<IActionResult> FindAsync(BuscarContrareciboRequest request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var data = await logic.FindAsync(request);
                response = new GenericResponse<BuscarContrareciboModel[]>
                {
                    Data = data,
                    Message = $"Se encontraron ${data.Length} registros.",
                    Status = true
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

        [HttpPost("find/v2")]
        public async Task<IActionResult> Find2Async(BuscarContrareciboV2Request request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var data = await logic.Find2Async(request);
                response = new GenericResponse<BuscarContrarecibo2Model[]>
                {
                    Data = data,
                    Message = $"Se encontraron {data.Length} registros.",
                    Status = true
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

        [HttpPost("paginated/contrarecibos")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetContrareciboPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetContrareciboPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("paginated/contrarecibos/{id}/detalle")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetContrareciboDetallePaginatedAsync(int id, [FromForm] PaginatedRequest request)
        {
            var res = await logic.GetContrareciboDetallePaginatedAsync(id, request);
            return Ok(res);
        }

        [HttpPost("obtener/contrarecibo/{id}")]
        public async Task<IActionResult> ObtenerContrareciboAsync(int id, [FromBody] ObtenerOptions options)
        {
            GenericResponse response = new GenericResponse();
            try
            {
                var data = await logic.ObtenerContrareciboAsync(id, options);
                response = new GenericResponse<ContrareciboViaje>()
                {
                    Status = true,
                    Message = "Contrarecibo obtenido",
                    Data = data
                };
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex.Message);
                response.Status = false;
                response.Message = ex.Message;
                return Ok(response);
            }
        }

        [HttpPost("obtener/por-nc/{id}")]
        public async Task<IActionResult> ObtenerViajesPorNCAsync(int id)
        {
            GenericResponse response = new GenericResponse();

            try
            {
                logger.LogInformation($"Obtener viajes por nota de credito {id}");

                var data = await logic.ObtenerViajesporNCAsync(id);
                response = new GenericResponse<ObtenerViajesPorNCResponse[]>
                {
                    Status = true,
                    Message = "Viajes recuperados",
                    Data = data
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, $"Obtener viajes por nota de credito {id}");
                response.Status = false;
                response.Message = ex.Message;
                return Ok(response);
            }

            return Ok(response);
        }

        [HttpPost("limpiar/por-nc/{id}")]
        public async Task<IActionResult> LimpiarViajesPorNCAsync(int id)
        {
            GenericResponse response = new GenericResponse();

            try
            {
                logger.LogInformation($"Limpiar viajes por nota de credito {id}");

                await logic.LimpiarViajesporNCAsync(id);
                response = new GenericResponse
                {
                    Status = true,
                    Message = "Viajes reestablecidos",
                };
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, $"Limpiar viajes por nota de credito {id}");
                response.Status = false;
                response.Message = ex.Message;
                return Ok(response);
            }

            return Ok(response);
        }
        #endregion

        #region Ordenes de trabajo
        [HttpPost("paginated/odt")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedOdtAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedODTAsync(request);
            return Ok(res);
        }

        [HttpPost("registrar/odt")]
        public async Task<IActionResult> RegistrarOdtAsync(RegistrarOrdenTrabajoRequest model)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var entity = model.Map();
                response = (await logic.RegistrarOdt(entity, token)).ToResponse();
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("obtener/odt/{id}")]
        public async Task<IActionResult> ObtenerOdtByIdAsync(int id)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = (await logic.ObtenerOdtAsync(id)).ToResponse();
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("obtener/odt/cliente/{id}")]
        public async Task<IActionResult> ObtenerOdtClienteByIdAsync(int id)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = (await logic.ObtenerOdtClienteAsync(id)).ToResponse();
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }
        #endregion

        #region Utilerias
        [HttpPost("consultar")]
        public async Task<IActionResult> ConsultarAsync(ConsultarViajesRequest request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                response = (await logic.ConsultarAsync(request)).ToResponse();
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("operacion/{id}")]
        public async Task<IActionResult> OperacionAsync(OperacionEnum id, [FromBody] OperacionRequest<dynamic> request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                var modelo = OperationFactory.GetModel(System.Enum.GetName(typeof(OperacionEnum), id), request.Modelo);
                response = await logic.HacerOperacionAsync(id, modelo);

            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }

        [HttpPost("conciliacion")]
        public async Task<IActionResult> ConciliacionAsync(ConciliacionViajeRequest request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                response = await logic.ConciliacionAsync(request);

            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);

        }
        #endregion 
    }
}
