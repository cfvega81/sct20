using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Linq;

namespace SCT.SecurityMS.Middlewares
{
    public class ValidateRouteMiddleware
    {
        private readonly RequestDelegate next;

        public ValidateRouteMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, Services.IAuthServices _authServices)
        {
            var paths = new[] {
                "/api/v1/auth/login",
                "/api/v1/auth/logout",
                "/api/v1/auth/validate"
            };

            if (httpContext.Request.Path.StartsWithSegments("/api") && !paths.Contains(httpContext.Request.Path.Value))
            {
                Services.AuthServices authServices = (Services.AuthServices)_authServices;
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
