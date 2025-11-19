using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;
using SCT.Common.Models;
using SCT.Common.Utils;

namespace SCT.PrinterService
{
    [Route("/api/v1/[controller]")]
    public class PrinterController : ControllerBase
    {
        private readonly ILogger<PrinterController> logger;
        private readonly PrinterWorker worker;

        public PrinterController(ILogger<PrinterController> _logger, PrinterWorker _worker) => (logger, worker) = (_logger, _worker);

        [EnableCors]
        [HttpPost("print")]
        public async Task<IActionResult> PrintAsync(PrintRequest request, CancellationToken cancellationToken)
        {
            var Event = "Inicia";
            var Method = this.GetLastMethod();
            var Message = "";
            try
            {
                logger.LogInformation(Constants.LOG_FORMAT, Event, Method, Message);
                var token = HttpContext.Request.Headers[HeaderNames.Authorization].FirstOrDefault()?.Split(" ").Last();
                var version = HttpContext.Request.Headers[Constants.SCT_VERSION_HEADER].FirstOrDefault();

                if (token == null || version == null)
                {
                    return Ok(new
                    {
                        message = "No tiene permitido el acceso a este servicio.",
                        status = false
                    });
                }

                var response = await worker.Print(request, token, version, cancellationToken);

                Event = "Finaliza";
                logger.LogInformation(Constants.LOG_FORMAT, Event, Method, Message);
                return Ok(new
                {
                    message = response.Message,
                    status = response.Status
                });
            }
            catch (Exception ex)
            {
                logger.LogInformation(Constants.LOG_ERROR_FORMAT, Method, ex.Message);
                return Ok(new
                {
                    message = ex.Message,
                    status = false
                });
            }
        }

        [EnableCors]
        [HttpGet("settings")]
        public async Task<IActionResult> SettingsAsync(CancellationToken cancellationToken)
        {
            return Ok(await worker.Settings(cancellationToken));
        }

        [EnableCors]
        [HttpGet("hostname")]
        public IActionResult Hostname()
        {
            return Ok(worker.GetHostName());
        }

    }
}
