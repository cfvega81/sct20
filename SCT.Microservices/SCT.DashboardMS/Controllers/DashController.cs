using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using SCT.DashboardMS.Logic;
using System.Threading.Tasks;

namespace SCT.DashboardMS.Controllers
{
    [EnableCors(Common.Constants.POLICY)]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DashController : ControllerBase
    {
        DashLogic dashLogic;

        public DashController(IDashLogic _dashLogic)
        {
            dashLogic = (DashLogic)_dashLogic;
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
