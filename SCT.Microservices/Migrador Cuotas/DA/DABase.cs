using Migrador_Cuotas.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Migrador_Cuotas.DA
{
    internal class DABase
    {
        private static global::System.Resources.ResourceManager resourceMan;
        internal static global::System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceMan, null))
                {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("Migrador_Cuotas.Properties.Resources", typeof(Resources).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }

        internal static string ConnectionMSSQL
        {
            get
            {
                return "Server=localhost;Database=alianza;Integrated Security=sspi;";
            }
        }

        internal static string ConnectionPG
        {
            get
            {
                return "Host=127.0.0.1;Database=sct20;Username=sct_user;Password=Sctp4$$w0rd";
            }
        }

        internal static string Query_ObtenerCajas
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("Migrador_Cuotas.Scripts.query_obtenercajas.sql");
                return 
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal static string Query_ObtenerCuotasPagadas
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("Migrador_Cuotas.Scripts.query_obtenercuotaspagadas.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }

        internal static string Query_ObtenerFecha
        {
            get
            {
                var stm =
                    typeof(DABase).Assembly.GetManifestResourceStream("Migrador_Cuotas.Scripts.query_obtenerfecha.sql");
                return
                    new StreamReader(stm).ReadToEnd();
            }
        }
    }
}
