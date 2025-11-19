using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace SCT.Common;

public static class Startup
{
	public static void CofigureServices(IServiceCollection services)
	{
        services.AddTransient<IWebHostDependency, LoadWebAppDependency>();
        services.AddTransient<IWebHostMiddleware, WebHostScripting>();
        services.AddTransient<ICacheResolver, CacheResolver>();
	}
}
