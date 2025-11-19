using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace SCT.Data
{
    public static class SCTDataContextExtensions
    {
        public static string GetSCTConnectionString(this IConfiguration configuration)
        {
            var builder = new Npgsql.NpgsqlConnectionStringBuilder(configuration.GetConnectionString("SCTContext"));
            builder.Password = Environment.GetEnvironmentVariable("SCTContext.Password");
            return builder.ConnectionString;
        }
    }
}
