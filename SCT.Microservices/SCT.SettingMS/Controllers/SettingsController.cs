using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SCT.Common.Models;
using SCT.Common.SettingMS;
using SCT.SettingMS.Logic;
using SCT.SettingMS.Models;
using System.Threading.Tasks;

namespace SCT.SettingMS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SettingsController : ControllerBase
    {
        private readonly ILogger<SettingsController> _logger;
        private readonly SettingLogic logic;

        public SettingsController(ILogger<SettingsController> logger, ISettingLogic _logic)
        {
            _logger = logger;
            logic = (SettingLogic)_logic;
        }

        [HttpPost("get")]
        public async Task<IActionResult> GetAsync([FromBody]string name)
        {
            var res = await logic.GetAsync(name);
            return Ok(res);
        }

        [HttpPost("update")]
        public async Task<IActionResult> UpdateAsync([FromBody]SettingModel model)
        {
            var omodel = SettingFactory.GetModel(model.Name, model.Data);
            TryValidateModel(omodel);
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    new ValidationProblemDetails(ModelState)
                    {
                        Title = "Una o mas propiedades no cumplen los requisitos de validación",
                        Status = 400
                    });
            }

            var res = await logic.UpdateAsync(model.Name, model.Data);
            return Ok(res);
        }
    }
}
