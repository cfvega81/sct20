using Microsoft.AspNetCore.Http;
using SCT.Common.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.MS.Middlewares
{
    public class ValidateMiddleware
    {
        private readonly RequestDelegate next;

        public ValidateMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, IAuthServices authServices)
        {
            var paths = new[] {
                "/api/v1/auth/login",
                "/api/v1/Auth/is-active"
            };

            if (httpContext.Request.Path.StartsWithSegments("/api") && !paths.Contains(httpContext.Request.Path.Value))
            {
                bool res = await authServices.IsActiveUserAsync(httpContext);

                if (res)
                {
                    res = await authServices.IsActiveSessionAsync(httpContext);
                }

                if (!res)
                {
                    httpContext.Response.StatusCode = 401;
                    await httpContext.Response.WriteAsync($"{{ status: false, message: \"Acceso denegado\" }}");

                    return;
                }
            }

            await next.Invoke(httpContext);
        }
    }
}
