using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Alianza.Contracts;
using SCT.Alianza.Security;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.Alianza.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CuotasController : ControllerBase
    {
        private readonly ILogger<CuotasController> logger;
        private readonly IAlianzaContext context;

        public CuotasController(ILogger<CuotasController> logger, IAlianzaContext context)
        {
            this.logger = logger;
            this.context = context;
        }

        /// <summary>
        /// Get all pending fees from Alianza's partners
        /// </summary>
        /// <param name="cancellationToken">cancellation token</param>
        /// <returns>Array of pending fees</returns>
        /// <remarks>
        ///     GET /obtener-cuotas-pendientes-por-pagar
        /// </remarks>
        /// <response code="200">Return the array of pending fees</response>
        /// <response code="204">No fees pending</response>
        /// <response code="401">No has access</response>
        [SCTAuthorize]
        [HttpGet("obtener-cuotas-pendientes-por-pagar")]
        [ProducesResponseType(typeof(Models.ObtenerPagoCuotasModel[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ObtenerCuotasPendientesPorPagar(CancellationToken cancellationToken)
        {
            try
            {
                logger.LogInformation($"Consume Api Started => {nameof(CuotasController)}.{nameof(ObtenerCuotasPendientesPorPagar)}");

                var result = await this.context.ObtenerPagoCuotas().ToArrayAsync(cancellationToken);

                logger.LogInformation($"Consume Api Finished => {nameof(CuotasController)}.{nameof(ObtenerCuotasPendientesPorPagar)}");
                if (result.Length == 0) { 
                    return NoContent(); 
                }
                return Ok(result);

            }
            catch (Exception ex)
            {
                logger.LogError($"Consume Api Error => {nameof(CuotasController)}.{nameof(ObtenerCuotasPendientesPorPagar)} | {ex}");
                throw;
            }
        }

        /// <summary>
        /// Get all pending fees to pay from Alianza's partners
        /// </summary>
        /// <param name="cancellationToken">cancellation token</param>
        /// <returns>Array of pending fees to pay</returns>
        /// <remarks>
        ///     GET /reporte-cuotas-no-pagadas
        /// </remarks>
        /// <response code="200">Return the array of pending fees to pay</response>
        /// <response code="204">No fees pending to pay</response>
        /// <response code="401">No has access</response>
        [SCTAuthorize]
        [HttpGet("reporte-cuotas-no-pagadas")]
        [ProducesResponseType(typeof(Models.ReporteCuotaNoPagada[]), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> ReporteCuotasNoPagadas(CancellationToken cancellationToken)
        {
            try
            {
                logger.LogInformation($"Consume Api Started => {nameof(CuotasController)}.{nameof(ReporteCuotasNoPagadas)}");

                var result = await this.context.FnReporteCuotasNoPagadas().ToArrayAsync(cancellationToken);

                logger.LogInformation($"Consume Api Finished => {nameof(CuotasController)}.{nameof(ReporteCuotasNoPagadas)}");
                if (result.Length == 0)
                {
                    return NoContent();
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError($"Consume Api Error => {nameof(CuotasController)},{nameof(ReporteCuotasNoPagadas)} | {ex}");
                throw;
            }
        }
    }
}
