using Microsoft.AspNetCore.Http;
using SCT.Common.Contracts;
using SCT.Common;
using System;
using System.Threading.Tasks;

namespace SCT.MS.Middlewares
{
    public class HandleErrorMiddleware
    {
        private readonly RequestDelegate next;

        public HandleErrorMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, IAuthServices _authServices)
        {
            try
            {
                await next.Invoke(httpContext);
            }
            catch (Exception ex)
            {
                httpContext.Response.StatusCode = 200;
                httpContext.Response.Clear();
                await httpContext.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
                {
                    status = false,
                    message = ex.GetMessages()
                }));
            }
        }
    }
}
