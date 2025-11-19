using Microsoft.AspNetCore.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.SecurityMS.Middlewares
{
    public static class MiddlewareExtension
    {
        public static IApplicationBuilder UseValidateMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ValidateMiddleware>();
            return app;
        }

        public static IApplicationBuilder UseValidateRouteMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<ValidateRouteMiddleware>();
            return app;
        }

        public static IApplicationBuilder UseHandleErrorMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<HandleErrorMiddleware>();
            return app;
        }

        public static IApplicationBuilder UseLoggerMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<LoggerMiddleware>();
            return app;
        }

    }
}
