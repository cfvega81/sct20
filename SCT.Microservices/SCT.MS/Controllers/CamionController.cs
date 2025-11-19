using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Mappings;
using SCT.Common.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CamionController : ControllerBase
    {
        private readonly ILogger<CamionController> logger;
        private readonly ICamionLogic logic;

        public CamionController(ILogger<CamionController> logger, ICamionLogic logic)
        {
            this.logger = logger;
            this.logic = logic;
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
        public async Task<IActionResult> RegisterAsync([FromBody] RegistraCamionModel model)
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
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizaCamionModel model)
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
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.ActivateAsync(id, token);
            return Ok(res);
        }

        [HttpPost("")]
        public IActionResult GetAll()
        {
            var res = logic.GetAll();
            return Ok(res);
        }

        [HttpPost("unassigned")]
        public async Task<IActionResult> GetUnassigned()
        {
            var res = await logic.GetUnassigned();
            return Ok(res);
        }

        [HttpPost("assigned/partner/{id}")]
        public async Task<IActionResult> GetAssigned(int id)
        {
            var res = await logic.GetAssigned(id);
            return Ok(res);
        }
    }
}
