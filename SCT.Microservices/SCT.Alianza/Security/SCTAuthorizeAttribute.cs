using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Alianza.Security
{
    public class SCTAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            ILogger<SCTAuthorizeAttribute> logger = context.HttpContext.RequestServices.GetService(typeof(ILogger<SCTAuthorizeAttribute>)) as ILogger<SCTAuthorizeAttribute>;
            IConfiguration config = context.HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration;
            if (!context.HttpContext.Request?.Headers.ContainsKey("Authorization") ?? false) {
                logger.LogError("Don't have authorization token");
                context.Result = new UnauthorizedResult();
                return;
            }
            if (!context.HttpContext.Request?.Headers.ContainsKey("SCT-Version") ?? false)
            {
                logger.LogError("Don't have sct version");
                context.Result = new UnauthorizedResult();
                return;
            }


            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault().Split(' ');
            var version = context.HttpContext.Request.Headers["SCT-Version"].FirstOrDefault();

            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", token[1]);
            httpClient.DefaultRequestHeaders.Add("SCT-Version", version);
            var services = new SCT.MS.Services.MSServices(config["AppSettings:SCT.MS.Services"], httpClient);
            var response = await services.IsActiveAsync();

            if (!response)
            {
                logger.LogError("Authorization failed");
                context.Result = new UnauthorizedResult();
                return;
            }
        }
    }
}
