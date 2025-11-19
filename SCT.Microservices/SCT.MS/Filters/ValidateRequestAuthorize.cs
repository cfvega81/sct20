using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SCT.Common.Contracts;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace SCT.MS.Filters
{
    public class ValidateRequestAuthorize : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            IAuthServices authServices = context.HttpContext.RequestServices.GetService<IAuthServices>();
            var resAuth = await authServices.ValidateRequestAuthorizeAsync(context.HttpContext);
            if (!resAuth.Status)
            {
                context.Result = new JsonResult(resAuth);
                return;
            }
            context.HttpContext.Request.Headers.Add("Auth-Id", resAuth.Data.Item1.ToString());
            context.HttpContext.Request.Headers.Add("Auth-Token", resAuth.Data.Item2?.ToString());
            await base.OnActionExecutionAsync(context, next);
        }
    }
}
