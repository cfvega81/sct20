using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.MS.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CuotaController : ControllerBase
    {
        private readonly ILogger<ClienteController> logger;
        private readonly ICuotaLogic logic;
        private readonly IAuthServices authServices;
        private readonly IWebHostEnvironment environment;

        public CuotaController(ILogger<ClienteController> logger, ICuotaLogic logic, IAuthServices authServices, IWebHostEnvironment environment)
        {
            this.logic = logic;
            this.logger = logger;
            this.authServices = authServices;
            this.environment = environment;
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("paginated/pagadas")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedPagadasAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedPagadasAsync(request);
            return Ok(res);
        }

        [HttpPost("paginated/canceladas")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedCanceladasAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedCanceladasAsync(request);
            return Ok(res);
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateAsync([FromBody] GenerarCuotaModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.GenerateAsync(model, token);
            return Ok(res);
        }

        [HttpPost("{id}/por-pagar")]
        public async Task<IActionResult> GetCuotasPorPagarSocio(int id)
        {
            var res = await logic.ObtenerCuotasPorPagarSocio(id);
            return Ok(res);
        }

        [HttpPost("{id}/pagadas")]
        public async Task<IActionResult> GetCuotasPagadasSocio(Guid id)
        {
            var res = await logic.ObtenerCuotasPagadasSocio(id);
            return Ok(res);
        }

        [HttpPost("{id}/pagadas/no-cfdi")]
        public async Task<IActionResult> GetCuotasPagadasSinComprobanteSocio(int id)
        {
            var res = await logic.ObtenerCuotasPagadasSinComprobanteSocio(id);
            return Ok(res);
        }

        [HttpPost("{id}/canceladas")]
        public async Task<IActionResult> GetCuotasCanceladasSocio(int id)
        {
            var res = await logic.ObtenerCuotasCanceladasSocio(id);
            return Ok(res);
        }

        [HttpPost("pagar")]
        public async Task<IActionResult> PagarCuotas([FromBody] PagarCuotaRequest request)
        {
            var q0 = request.Cuotas.Where(e => e.PorPagar > 0 || e.Descuento > 0);
            if (!q0.Any())
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = "No se ha especificado lo que se va pagar"
                });

            (int, string) auth = (-1, null);
            /* Verificamos si hay descuentos */
            var q1 = request.Cuotas.Where(e => e.Descuento > 0);
            if (q1.Any())
            {
                var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
                if (!resAuth.Status)
                    return Ok(resAuth);
                auth = resAuth.Data;
            }

            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.PagarCuotasAsync(request, token, auth, environment.WebRootPath);
            return Ok(res);
        }

        [HttpPost("cancelar")]
        public async Task<IActionResult> CancelarCuotas([FromBody] CuotaPorCancelarModel[] cuotas)
        {
            /* Verificamos si hay descuentos */
            var resAuth = await authServices.ValidateRequestAuthorizeAsync(HttpContext);
            if (!resAuth.Status)
                return Ok(resAuth);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.CancelarCuotasAsync(cuotas, token, resAuth.Data);
            return Ok(res);
        }

        [HttpPost("cancelar/pago")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> CancelarPagoCuotas([FromBody] ReciboCuotasPagadasPorCancelarModel cuotaPago)
        {
            var auth = authServices.GetValidateRequestAuthorize(HttpContext);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.CancelaReciboCuotasPagadasAsync(cuotaPago, token, auth);
            return Ok(res);
        }

        [HttpPost("cancelar/pagadas")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> CancelarCuotasPagadas([FromBody] CuotasPagadasPorCancelarModel cuotasPagadas)
        {
            var auth = authServices.GetValidateRequestAuthorize(HttpContext);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.CancelaCuotasPagadasAsync(cuotasPagadas, token, auth);
            return Ok(res);
        }
    }
}
