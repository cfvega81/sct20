using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CajaController : ControllerBase
    {
        private readonly ILogger<CajaController> logger;
        private readonly ICajaLogic logic;

        public CajaController(ILogger<CajaController> logger, ICajaLogic logic)
        {
            this.logger = logger;
            this.logic = logic;
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("saldo")]
        public async Task<IActionResult> GetSaldoAsync()
        {
            try
            {
                return Ok(new GenericResponse<decimal>
                {
                    Data = await logic.ObtenerSaldoCajaAsync(),
                    Status = true,
                    Message = "Ok"
                });
            }
            catch (System.Exception ex)
            {
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(CajaRequest request)
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                var caja = new Caja
                {
                    Concepto = request.Concepto,
                    Importe = request.Tipo == TipoMovimientoCaja.Salida ? -request.Importe : request.Importe,
                    Token = token
                };

                await logic.RegistrarMovimientoAsync(caja);

                return Ok(new GenericResponse
                {
                    Status = true,
                    Message = "Se ha registrado el movimiento de caja con éxito"
                });
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Error al registrar movimiento de caja");
                return Ok(new GenericResponse
                {
                    Status = false,
                    Message = "Se ha generado un error al registrar el movimiento de caja"
                });
            }
        }
    }
}
