using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace SCT.Test
{
    public class Startup
    {
        public IConfigurationRoot Configuration { get; set; }

        public Startup(IHostEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddEnvironmentVariables();

            Configuration = builder.Build();    
        }

        public void ConfigureServices(IServiceCollection services)
        {
            Logic.Startup.ConfigureServices(services);
        }

        public void Configure(IApplicationBuilder app)
        {

        }
    }
}
