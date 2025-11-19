using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using NLog.Web;
using SCT.Common.Models;
using SCT.MS.Middlewares;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace SCT.MS
{
    public class Startup
    {
        NLog.Logger logger;

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            logger.Info("Configurando servicios...");
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            AppSettings config = new AppSettings();
            Configuration.GetSection("AppSettings").Bind(config);
            services.AddSingleton(config);

            services.AddLocalization();

            var secure = new AppSecureSettings();
            secure.Secret = Environment.GetEnvironmentVariable("Secret");
            secure.Key = Environment.GetEnvironmentVariable("Key");
            services.AddSingleton(secure);

            Common.Startup.CofigureServices(services);
            Logic.Startup.ConfigureServices(services);

            services.AddCors(options =>
            {
                var headers_req = new [] { "Authorization", "Content-Type", "Authorization-Operation", VersionMiddleware.HEADER_VERSION };
                var headers_res = new[] { "Content-Disposition", "SCT-Version" };

                logger.Info("Configurando CORS...");
                var ip = System.Net.Dns.GetHostAddresses(Environment.MachineName).Where(e => e.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault();
                var dirs = new[] { ip.ToString(), Environment.MachineName.ToUpper(), Environment.MachineName.ToLower(), "localhost", "127.0.0.1" };
                var ldirs = new List<string>();
                ldirs.AddRange(dirs);

                var allowOriginsObjects = Configuration.GetValue(typeof(string), "AllowedHosts");
                if (allowOriginsObjects != null)
                {
                    var parts = allowOriginsObjects.ToString().Split(',');
                    ldirs.AddRange(parts);
                }
                var urls = ldirs.Distinct().ToArray();
                options.AddPolicy(Common.Constants.POLICY, builder =>
                {
                    builder
                        .WithHeaders(headers_req)
                        .WithMethods("POST", "OPTIONS")
                        .WithOrigins(urls)
                        .AllowCredentials()
                        .WithExposedHeaders(headers_res.Union(new[] { "Refresh-Token" }).ToArray());
                });
                options.AddPolicy(Common.Constants.DOWNLOADPOLICY, builder =>
                {
                    builder
                        .WithHeaders(headers_req)
                        .WithMethods("GET", "OPTIONS")
                        .WithOrigins(urls)
                        .DisallowCredentials()
                        .WithExposedHeaders(headers_res);
                });
            });

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    logger.Info("Configurando JWT...");
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(secure.Secret)),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
                });

            services.AddControllers()
                .AddJsonOptions(x =>
                {
                    logger.Info("Configurando controllers...");
                    x.JsonSerializerOptions.PropertyNamingPolicy = new Common.SnakeNamingPolicy();
                });

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Version = "v1",
                    Title = "SCT.MS API",
                    Description = "API use to consume SCT system"
                });

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
            });

            services.AddControllersWithViews(options =>
            {
                logger.Info("Configurando vistas...");
                var formatter = options.InputFormatters.OfType<Microsoft.AspNetCore.Mvc.Formatters.SystemTextJsonInputFormatter>().FirstOrDefault();
                formatter.SupportedMediaTypes.Add("multipart/form-data");
                formatter.SupportedMediaTypes.Add("application/octet-stream");
                formatter.SupportedMediaTypes.Add("image/svg+xml");
            });

            logger.Info("Servicios configurados...");
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            logger.Info("Configurando aplicacion...");
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                });
            }
            var language = "es-MX";
            var supportedCultures = new[] { new CultureInfo(language) };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(language),
                SupportedCultures = supportedCultures,
                FallBackToParentCultures = false,
                SupportedUICultures = supportedCultures,
                FallBackToParentUICultures = false,
            });

            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(language);
 
            app.UseStaticFiles();

            app.UseRouting();

            app.UseCors();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseVersionMiddleware();
            
            app.UseHandleErrorMiddleware();

            app.UseValidateMiddleware();

            app.UseValidateRouteMiddleware();

            app.UseLoggerMiddleware();

            app.UseEndpoints(endpoints =>
            {
                logger.Info("Configurando end points...");
                endpoints.MapControllers();

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

            });
            logger.Info("aplicacion configurada...");
        }
    }
}
