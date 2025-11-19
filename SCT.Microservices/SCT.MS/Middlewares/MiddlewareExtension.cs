using Microsoft.AspNetCore.Builder;

namespace SCT.MS.Middlewares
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

        public static IApplicationBuilder UseVersionMiddleware(this IApplicationBuilder app)
        {
            app.UseMiddleware<VersionMiddleware>();
            return app;
        }
    }
}
