using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Models;
using SCT.LoggerMS.Logic;
using System.Threading.Tasks;

namespace SCT.LoggerMS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LoggerController : ControllerBase
    {
        private readonly ILogger<LoggerController> _logger;
        private readonly LoggerLogic logic;

        public LoggerController(ILogger<LoggerController> logger, ILoggerLogic _logic)
        {
            _logger = logger;
            logic = (LoggerLogic)_logic;
        }

        [HttpPost("get-paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }
    }
}
