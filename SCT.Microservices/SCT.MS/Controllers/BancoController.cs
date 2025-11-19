using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Mappings;
using SCT.Common.Models;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class BancoController : ControllerBase
    {
        private readonly ILogger<BancoController> logger;
        private readonly IBancoLogic logic;

        public BancoController(ILogger<BancoController> logger, IBancoLogic logic)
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
        public async Task<IActionResult> RegisterAsync([FromBody] RegistrarBancoModel model)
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
        public async Task<IActionResult> UpdateAsync([FromBody] ActualizaBancoModel model)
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

        [HttpPost("status/{estatus}")]
        public IActionResult GetFromStatus(Estatus estatus)
        {
            var res = logic.GetFromEstatus(estatus);
            return Ok(res);
        }
    }
}
