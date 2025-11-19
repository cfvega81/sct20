using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Middlewares
{
    public class ValidateMiddleware
    {
        private readonly RequestDelegate next;

        public ValidateMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, Services.IAuthServices _authServices)
        {
            var paths = new[] {
                "/api/v1/auth/login",
            };

            if (httpContext.Request.Path.StartsWithSegments("/api") && !paths.Contains(httpContext.Request.Path.Value))
            {
                Services.AuthServices authServices = (Services.AuthServices)_authServices;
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
