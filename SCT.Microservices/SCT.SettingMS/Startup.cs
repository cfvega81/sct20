using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using SCT.SecurityMS.Middlewares;
using System.Linq;
using System.Text;

namespace SCT.SettingMS
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<Common.Models.AppSettings>(Configuration.GetSection("AppSettings"));

            Common.Models.AppSettings config = new Common.Models.AppSettings();
            Configuration.GetSection("AppSettings").Bind(config);

            services.AddScoped<Data.IUsersData, Data.UsersData>();
            services.AddScoped<Data.IPasssData, Data.PasssData>();
            services.AddScoped<Data.ISessionData, Data.SessionData>();
            services.AddScoped<Data.IRoutesData, Data.RoutesData>();
            services.AddScoped<Data.ILoggerData, Data.LoggerData>();
            services.AddScoped<Data.ISettingData, Data.SettingData>();
            services.AddScoped<Logic.ISettingLogic, Logic.SettingLogic>();
            services.AddScoped<SecurityMS.Services.IAuthServices, SecurityMS.Services.AuthServices>();

            services.AddCors(options =>
            {
                var ip = System.Net.Dns.GetHostAddresses(System.Environment.MachineName).Where(e => e.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).FirstOrDefault();
                var dirs = new[] { ip.ToString(), System.Environment.MachineName, "localhost", "127.0.0.1", "0.0.0.0" };
                options.AddPolicy(Common.Constants.POLICY, builder =>
                {
                    builder.AllowAnyHeader()
                        .AllowAnyMethod()
                        .WithOrigins(dirs.Select(e => $"http://{e}:{Common.Constants.APP_PORT}").ToArray())
                        .DisallowCredentials()
                        .WithExposedHeaders("Refresh-Token");
                });
            });

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(config.Secret)),
                        ValidateIssuer = false,
                        ValidateAudience = false
                    };
                });

            services.AddControllers()
                .AddJsonOptions(x =>
                {
                    x.JsonSerializerOptions.PropertyNamingPolicy = new Common.SnakeNamingPolicy();
                });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseCors();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseValidateMiddleware();

            app.UseValidateRouteMiddleware();

            app.UseLoggerMiddleware();
          
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers()
                ;
            });
        }
    }
}
