using FastReport.Data;
using FastReport.Utils;
using Microsoft.Extensions.DependencyInjection;
using SCT.CFDI;
using SCT.Common.Contracts;

namespace SCT.Logic;

public static class Startup
{
	public static void ConfigureServices(IServiceCollection services)
	{
		RegisteredObjects.AddConnection(typeof(PostgresDataConnection));
		ConfigureAuth(services);
		ConfigureRoutes(services);
		ConfigureDash(services);
		ConfigureEmployees(services);
		ConfigureLogger(services);
		ConfigureSetting(services);
		ConfigureFE(services);
		ConfigureCatalogs(services);
		ConfigureOperacion(services);
        ConfigureReports(services);
	}

	public static void ConfigureCatalogs(IServiceCollection services)
	{
        Data.Startup.ConfigureCatalogs(services);

		services.AddScoped<IPermisoLogic, PermisoLogic>();
		services.AddScoped<ICamionLogic, CamionLogic>();
		services.AddScoped<IBancoLogic, BancoLogic>();
        services.AddScoped<ISocioLogic, SocioLogic>();
		services.AddScoped<IClienteLogic, ClienteLogic>();
	}

	public static void ConfigureAuth(IServiceCollection services)
	{
        Data.Startup.ConfigureAuth(services);
		services.AddScoped<IAuthServices, AuthServices>();
	}

	public static void ConfigureFE(IServiceCollection services)
	{
        Data.Startup.ConfigureFE(services);
		services.AddScoped<IFELogic, FELogic>();
	}

	public static void ConfigureRoutes(IServiceCollection services)
	{
        Data.Startup.ConfigureRoutes(services);
		services.AddScoped<IRouteLogic, RouteLogic>();
	}

	public static void ConfigureDash(IServiceCollection services)
	{
        Data.Startup.ConfigureDash(services);
        services.AddScoped<IDashLogic, DashLogic>();
	}

	public static void ConfigureEmployees(IServiceCollection services)
	{
        Data.Startup.ConfigureEmployees(services);
		services.AddScoped<IEmployeeLogic, EmployeeLogic>();
	}

	public static void ConfigureLogger(IServiceCollection services)
	{
        Data.Startup.ConfigureLogger(services);
		services.AddScoped<ILoggerLogic, LoggerLogic>();
	}

	public static void ConfigureSetting(IServiceCollection services)
	{
        Data.Startup.ConfigureSetting(services);
        services.AddScoped<ISettingLogic, SettingLogic>();
	}

	public static void ConfigureOperacion(IServiceCollection services)
	{
        Data.Startup.ConfigureOperacion(services);
		services.AddScoped<ICuotaLogic, CuotaLogic>();
		services.AddScoped<IComprobanteLogic, ComprobanteLogic>();
		services.AddTransient(typeof(ProcesadorComprobantes));
		services.AddScoped<IViajeLogic, ViajeLogic>();
		services.AddScoped<IPrinterLogic, PrinterLogic>();
		services.AddScoped<ICajaLogic, CajaLogic>();
		services.AddScoped<ILiquidacionesLogic, LiquidacionesLogic>();
		services.AddScoped<IImportadorLogic, ImportadorLogic>();
    }

    public static void ConfigureReports(IServiceCollection services) { 
        services.AddScoped<IReporteLogic, ReportesLogic>(); 
    }
}
