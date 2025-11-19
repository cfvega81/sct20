using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SCT.Common.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Middlewares
{
    public class ValidateRouteMiddleware
    {
        private readonly RequestDelegate next;

        public ValidateRouteMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, IAuthServices authServices)
        {
            var paths = new[] {
                "/api/v1/auth/login",
                "/api/v1/auth/logout",
                "/api/v1/auth/validate",
                "/api/v1/Auth/is-active"
            };

            if (httpContext.Request.Path.StartsWithSegments("/api") && !paths.Contains(httpContext.Request.Path.Value) && httpContext.GetEndpoint() is RouteEndpoint)
            {
                bool res = await authServices.ValidateAsync(httpContext);

                if (!res)
                {
                    httpContext.Response.StatusCode = 403;
                    await httpContext.Response.WriteAsync($"{{ status: false, message: \"Acceso denegado\" }}");

                    return;
                }

                if (httpContext.Request.Path.Value.Contains("get-paginated"))
                {
                    httpContext.Request.EnableBuffering();
                }
            }

            await next.Invoke(httpContext);
        }
    }
}
