using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using SCT.Common.Contracts;
using System.Threading.Tasks;

namespace SCT.MS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DashController : ControllerBase
    {
        IDashLogic dashLogic;

        public DashController(IDashLogic _dashLogic)
        {
            dashLogic = _dashLogic;
        }

        [HttpPost("facturacion")]
        public async Task<IActionResult> GetBilling()
        {
            var res = await dashLogic.GetBillingAsync();
            return Ok(res);
        }

        [HttpPost("facturacion/cuota/{anio}/{mes}")]
        public async Task<IActionResult> GetQuoteBilling(int anio, int mes)
        {
            var res = await dashLogic.GetQuotaBillingAsync(anio, mes);
            return Ok(res);
        }

        [HttpPost("facturacion/viajes/{anio}/{mes}")]
        public async Task<IActionResult> GetTravelBilling(int anio, int mes)
        {
            var res = await dashLogic.GetTravelBillingAsync(anio, mes);
            return Ok(res);
        }
    }
}
