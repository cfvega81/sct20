using FastReport.Import.ListAndLabel;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NLog.LayoutRenderers.Wrappers;
using OfficeOpenXml.ConditionalFormatting;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using SCT.Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ImportadorController : ControllerBase
    {
        private readonly ILogger<ImportadorController> logger;
        private readonly AppSettings appSettings;
        private readonly IImportadorLogic logic;
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public ImportadorController(
            ILogger<ImportadorController> _logger,
            IImportadorLogic _logic,
            AppSettings _appSettings,
            IWebHostEnvironment _environment,
            IConfiguration configuration) =>
            (logger, logic, appSettings, environment, this.configuration) =
                (_logger, _logic, _appSettings, _environment, configuration);

        [HttpPost("obtener/socios/deudores")]
        public async Task<IActionResult> ObtenerSociosDeudoresAsync()
        {
            JsonElement.ArrayEnumerator json_cuotas = default(JsonElement.ArrayEnumerator);
            JsonElement.ArrayEnumerator json_socios = default(JsonElement.ArrayEnumerator);
            var lista = new List<string>();

            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault().Split(' ');
                var version = HttpContext.Request.Headers["SCT-Version"].FirstOrDefault();

                var httpClient = new System.Net.Http.HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token[0]);
                httpClient.DefaultRequestHeaders.Add("SCT-Version", version);
                var services = new SCT.Alianza.Services.AlianzaServices(configuration["AppSettings:SCT.Alianza.Services"], httpClient);

                var resultApi = await services.ObtenerCuotasPendientesPorPagarAsync();

                var resultSocioId = resultApi.Select(e=>e.SocioId).Distinct().ToList();   

                foreach (var id in resultSocioId)
                {
                    var result = await logic.ObtenerCuotasMigradas(id);
                    var depuradas = (from a in resultApi
                                     where a.SocioId == id
                                     join b in result on a.CuotaDetalleId equals b into bg
                                     from d in bg.DefaultIfEmpty(-1)
                                     where d == -1
                                     select a).ToArray();
                    if (depuradas.Any())
                    {
                        var item_json = resultApi.Where(e => e.SocioId == id).FirstOrDefault();
                        var resultToAdd = new
                        {
                            SocioId = id,
                            NombreCompleto = item_json.RazonSocial,
                            Cantidad = depuradas.Length,
                            Cuotas = depuradas.Select(e => new
                            {
                                e.FechaCobro,
                                e.CuotaDetalleId,
                                e.Concepto,
                                e.Cantidad
                            }).ToArray(),
                        };
                        lista.Add(System.Text.Json.JsonSerializer.Serialize(resultToAdd));
                    }
                }

                return Ok($"[{lista.Aggregate((a, b) => $"{a}, {b}")}]");
            }
            catch(Exception ex)
            {
                return Ok(ex.ToResponse());
            }
            finally
            {
                lista.Clear();
                lista.TrimExcess();
                lista = null;
                json_cuotas.Dispose();
                json_socios.Dispose();
            }

        }

        [HttpPost("obtener/socios")]
        public async Task<IActionResult> ObtenerSociosAsync(List<int> sociosId)
        {
            throw new System.Exception();
            //return Ok(result.BuscarSociosPorIdResult);
        }

        [HttpPost("obtener/cuotas/importadas/{socioId}")]
        public async Task<IActionResult> ObtenerCuotasImportadas(int socioId)
        {
            try
            {
                var result = (await logic.ObtenerCuotasMigradas(socioId)).ToResponse();
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Error al consumir ObtenerCuotasImportadas");
                var result = ex.ToResponse();
                return Ok(result);
                
            }
        }

        [HttpPost("importar/cuotas")]
        public async Task<IActionResult> ImportarCuotasAsync([FromBody] ImportadorCuotaModel model)
        {
            try
            {
                var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                var result = (await logic.ImportarCuotasAsync(model, token)).ToResponse();
                return Ok(result);                     
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Error al consumir ObtenerCuotasImportadas");
                var result = ex.ToResponse();
                return Ok(result);

            }
        }
    }
}
