using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT.MigrarCuotas.DA
{
    internal class DABase
    {
        private readonly IConfiguration configuration;
        public DABase(IConfiguration _configuration) => (configuration) = (_configuration);

        internal string ConnectionMSSQL
        {
            get
            {
                return configuration.GetConnectionString("ALIContext");
            }
        }

        internal string ConnectionPG
        {
            get
            {
                return $"{configuration.GetConnectionString("SCTContext")}Password={configuration.GetConnectionString("SCTContext.Password")};";
            }
        }

        internal string Query_ObtenerCajas
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("SCT.MigrarCuotas.Scripts.query_obtenercajas.sql");
                return 
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal string Query_ObtenerCuotas
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("SCT.MigrarCuotas.Scripts.query_obtenercuotas.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal string Query_ObtenerCuotasPagadas
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("SCT.MigrarCuotas.Scripts.query_obtenercuotaspagadas.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal string Query_ObtenerFecha
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("SCT.MigrarCuotas.Scripts.query_obtenerfecha.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal string Script_AgregarCaja
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("SCT.MigrarCuotas.Scripts.script_agregarcaja.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }
    }
}
