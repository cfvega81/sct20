using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.EmployeeMS.Models;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Mappings;
using SCT.EmployeeMS.Logic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.EmployeeMS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly EmployeeLogic logic;

        public EmployeeController(ILogger<EmployeeController> logger, IEmployeeLogic _logic)
        {
            _logger = logger;
            logic = (EmployeeLogic)_logic;
        }

        private int getUserId(string token)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            var payload = tokenHandler.ReadJwtToken(token);
            var user_id = int.Parse(payload.Claims.First(e => e.Type == "nameid").Value);
            return user_id;
        }

        [HttpPost("current")]
        public async Task<IActionResult> Current()
        {
            var token = HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (string.IsNullOrEmpty(token)) return Ok(new GenericResponse {
                Status = false,
                Message = "Acceso denegado."
            });

            var user_id = getUserId(token);
            var res = await logic.GetAsync(user_id);

            return Ok(res);
        }

        [HttpPost("get/by/email/{email}")]
        public async Task<IActionResult> GetByEmailAsync(string email)
        {
            var res = await logic.GetByEmailAsync(email);
            return Ok(res);
        }

        [HttpPost("get-paginated")]
        [Consumes("application/x-www-form-urlencoded")]
        public async Task<IActionResult> GetPaginatedAsync([FromForm]PaginatedRequest request)
        {
            var res = await logic.GetPaginatedAsync(request);
            return Ok(res);
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] NewEmployeeModel employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await logic.RegisterAsync(employee.Map());
            return Ok(res);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody] EmployeeModel employee)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await logic.UpdateAsync(employee.Map());
            return Ok(res);
        }

        [HttpPost("suspend")]
        public async Task<IActionResult> SuspendAsync([FromBody] int user_id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await logic.SuspendAsync(user_id);
            return Ok(res);
        }

        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAsync([FromBody] int user_id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var res = await logic.ActivateAsync(user_id);
            return Ok(res);
        }
    }

}