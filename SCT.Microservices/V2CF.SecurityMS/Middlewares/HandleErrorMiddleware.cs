using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Middlewares
{
    public class HandleErrorMiddleware
    {
        private readonly RequestDelegate next;

        public HandleErrorMiddleware(RequestDelegate _next)
        {
            next = _next;
        }

        public async Task Invoke(HttpContext httpContext, Services.IAuthServices _authServices)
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
                    Status = false,
                    Message = ex.InnerException?.Message ?? ex.Message
                }));
            }
        }
    }
}
