using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Mappings;
using SCT.Common.Models;
using SCT.MS.Filters;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly ILogger<ClienteController> logger;
        private readonly IClienteLogic logic;
        private readonly IAuthServices authServices;

        public ClienteController(ILogger<ClienteController> logger, IClienteLogic logic, IAuthServices authServices)
        {
            this.logger = logger;
            this.logic = logic;
            this.authServices = authServices;
        }

        [HttpPost("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var res = await logic.GetAsync(id);
            return Ok(res);
        }

        [HttpPost("paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm] PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegistraClienteModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var res = await logic.RegisterAsync(model.Map(), token);
            return Ok(res);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizaClienteModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var res = await logic.UpdateAsync(model.Map(), token);
            return Ok(res);
        }

        [HttpPost("suspend")]
        public async Task<IActionResult> SuspendAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            var res = await logic.SuspendAsync(id, token);
            return Ok(res);
        }

        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await logic.ActivateAsync(id);
            return Ok(res);
        }

        [HttpPost("get-all")]
        public IActionResult GetAll()
        {
            var res = logic.GetAll();
            return Ok(res);
        }

        [HttpPost("update/{id}/rfc")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> ChangeRfcAsync(int id, [FromBody] CambiarRFCModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var auth = authServices.GetValidateRequestAuthorize(HttpContext);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.ChangeRfcAsync(id, model, token, auth);
            return Ok(res);
        }
    }
}
