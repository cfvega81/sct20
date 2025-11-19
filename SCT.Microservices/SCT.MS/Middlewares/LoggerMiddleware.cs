using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SCT.Common.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Middlewares
{
    public class LoggerMiddleware
    {
        private readonly RequestDelegate next;

        public LoggerMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, ILoggerData loggerData)
        {
            var genericEndPoint = httpContext.GetEndpoint();

            if (httpContext.Request.Path.Value.Contains("/api") && genericEndPoint is RouteEndpoint)
            {
                var token = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last() ?? string.Empty;

                RouteEndpoint endPoint = (RouteEndpoint)genericEndPoint;

                var path = $"/{endPoint.RoutePattern.RawText.Replace("{", ":").Replace("}", "").ToLower()}";
                path = path.Replace(":guid", "");

                var log = await loggerData.LogAsync(token, path);

                await next.Invoke(httpContext);

                await loggerData.UpdateAsync(log.LoggerId, httpContext.Response.StatusCode.ToString());
            }
            else
            {
                await next.Invoke(httpContext);
            }
        }
    }
}
