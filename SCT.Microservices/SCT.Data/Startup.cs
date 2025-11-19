using Microsoft.Extensions.DependencyInjection;
using SCT.Common.Contracts;
using SCT.Data;

namespace SCT.Data;

public static class Startup
{
	public static void ConfigureServices(IServiceCollection services)
	{
		ConfigureAuth(services);
		ConfigureRoutes(services);
		ConfigureDash(services);
		ConfigureEmployees(services);
		ConfigureLogger(services);
		ConfigureSetting(services);
		ConfigureFE(services);
		ConfigureCatalogs(services);
		ConfigureOperacion(services);
	}

	public static void ConfigureCatalogs(IServiceCollection services)
	{
		services.AddScoped<ISocioData, SocioData>();
		services.AddScoped<IClienteData, ClienteData>();
	}

	public static void ConfigureAuth(IServiceCollection services)
	{
		services.AddScoped<IUsersData, UsersData>();
		services.AddScoped<IPasssData, PasssData>();
		services.AddScoped<ISessionData, SessionData>();
		services.AddScoped<IRoutesData, RoutesData>();
		services.AddScoped<IAuthorizeData, AuthorizeData>();
	}

	public static void ConfigureFE(IServiceCollection services)
	{
		services.AddScoped<IFEData, FEData>();
	}

	public static void ConfigureRoutes(IServiceCollection services)
	{
		services.AddScoped<IRoutesData, RoutesData>();
	}

	public static void ConfigureDash(IServiceCollection services)
	{
	}

	public static void ConfigureEmployees(IServiceCollection services)
	{
		services.AddScoped<IUsersData, UsersData>();
		services.AddScoped<IEmployeeData, EmployeeData>();
	}

	public static void ConfigureLogger(IServiceCollection services)
	{
		services.AddScoped<ILoggerData, LoggerData>();
	}

	public static void ConfigureSetting(IServiceCollection services)
	{
	}

	public static void ConfigureOperacion(IServiceCollection services)
	{
		services.AddScoped<ISCTData, SCTData>();
    }
}
