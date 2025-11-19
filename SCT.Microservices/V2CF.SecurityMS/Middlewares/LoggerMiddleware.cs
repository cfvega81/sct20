using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Middlewares
{
    public class LoggerMiddleware
    {
        private readonly RequestDelegate next;

        public LoggerMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, Services.IAuthServices _authServices, Data.ILoggerData _loggerData)
        {
            var loggerData = (Data.LoggerData)_loggerData;

            var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last() ?? string.Empty;

            RouteEndpoint endPoint = (RouteEndpoint)httpContext.GetEndpoint();

            var path = $"/{endPoint.RoutePattern.RawText.Replace("{", ":").Replace("}", "").ToLower()}";

            var log = await loggerData.LogAsync(token, path);

            await next.Invoke(httpContext);

            await loggerData.UpdateAsync(log.Logger_Id, httpContext.Response.StatusCode.ToString());
        }
    }
}
