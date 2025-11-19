
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SCT.Common;
using System;
using System.Threading.Tasks;

namespace SCT.MS.Middlewares
{
    public class VersionMiddleware
    {
        public const string HEADER_VERSION = "SCT-Version";
        public readonly string CURRENT_VERSION;

        private readonly RequestDelegate next;
        public VersionMiddleware(RequestDelegate _next)
        {
            next = _next;
            this.CURRENT_VERSION = Environment.GetEnvironmentVariable(Constants.ENVIRONMENT_VERSION_NAME);
        }

        public async Task Invoke(HttpContext httpContext)
        {
            if (httpContext.Request.Path != "/api/v1/auth/login"
                && httpContext.Request.Method == HttpMethods.Post
                && !httpContext.Request.Headers.ContainsKey(HEADER_VERSION))
            {
                var message = JsonConvert.SerializeObject(new
                {
                    status = false,
                    message = "Debe actualizar el navegador para continuar con sus actividades."
                });
                httpContext.Response.StatusCode = 200;
                httpContext.Response.ContentType = Constants.MimeTypes.JSON;
                httpContext.Response.Headers.Add(HEADER_VERSION, CURRENT_VERSION);
                await httpContext.Response.WriteAsync(message);
                return;
            }

            httpContext.Response.OnStarting(state =>
            {
                var context = (HttpContext)state;
                context.Response.Headers.Add(HEADER_VERSION, CURRENT_VERSION);
                return Task.CompletedTask;
            }, httpContext);

            await next.Invoke(httpContext);
        }
    }
}
