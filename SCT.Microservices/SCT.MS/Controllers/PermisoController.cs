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
    public class PermisoController : ControllerBase
    {
        private readonly ILogger<PermisoController> logger;
        private readonly IPermisoLogic logic;
        private readonly IAuthServices authServices;
        public PermisoController(ILogger<PermisoController> logger, IPermisoLogic logic, IAuthServices authServices)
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
        [ValidateRequestAuthorize]
        public async Task<IActionResult> RegisterAsync([FromBody] RegistraPermisoModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int.TryParse(HttpContext.Request.Headers["Auth-Id"].FirstOrDefault()?.Split(" ").Last(), out int authId);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.RegisterAsync(model.Map(), token, authId);
            return Ok(res);
        }

        [HttpPost("update")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizaPermisoModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int.TryParse(HttpContext.Request.Headers["Auth-Id"].FirstOrDefault()?.Split(" ").Last(), out int authId);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.UpdateAsync(model.Map(), token, authId);
            return Ok(res);
        }

        [HttpPost("suspend")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> SuspendAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int.TryParse(HttpContext.Request.Headers["Auth-Id"].FirstOrDefault()?.Split(" ").Last(), out int authId);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.SuspendAsync(id, token, authId);
            return Ok(res);
        }

        [HttpPost("activate")]
        [ValidateRequestAuthorize]
        public async Task<IActionResult> ActivateAsync([FromBody] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int.TryParse(HttpContext.Request.Headers["Auth-Id"].FirstOrDefault()?.Split(" ").Last(), out int authId);
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            var res = await logic.ActivateAsync(id, token, authId);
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

        [HttpPost("untrucked/{id}")]
        public async Task<IActionResult> GetUntrucked(int id)
        {
            var res = await logic.GetUntrucked(id);
            return Ok(res);
        }

        [HttpPost("assigned/partner/{id}")]
        public async Task<IActionResult> GetAssigned(int id)
        {
            var res = await logic.GetAssigned(id);
            return Ok(res);
        }

        [HttpPost("selection")]
        public async Task<IActionResult> GetSelectionAsync([FromBody] int[] ids)
        {
            var res = await logic.GetManyAsync(ids);
            return Ok(res);
        }

        [HttpPost("find")]
        public async Task<IActionResult> FindAsync(FindPermisoModel request)
        {
            GenericResponse response = null;
            try
            {
                if (!ModelState.IsValid)
                    return null;
                response = await logic.FindAsync(request);
            }
            catch (System.Exception ex)
            {
                response = new GenericResponse();
                response.Status = false;
                response.Message = ex.Message;
            }
            return Ok(response);
        }
    }
}
