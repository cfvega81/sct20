using Microsoft.Extensions.Configuration;
using SCT.Pruebas.Modelos;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SCT.Pruebas.PagosComprobantes
{
    internal class PagosPrimosPorCelia
    {
        private readonly IConfiguration configuration;

        public PagosPrimosPorCelia(IConfiguration _configuration) => (configuration) = (_configuration);

        public async Task Execute()
        {
            int ndx = 1;
            decimal importe = 0;
            decimal importeR = 0;
            decimal traslados = 0;
            decimal trasladosR = 0;
            decimal retenciones = 0;
            decimal retencionesR = 0;
            decimal total = 0;
            decimal totalR = 0;

            Action<decimal> fn = v =>
            {
                Console.WriteLine("{0,58} {1,12} {2,18} {3,12} {4,10}"
                    , Math.Round(v, 2, MidpointRounding.AwayFromZero)
                    , Math.Round(v, 2, MidpointRounding.ToEven)
                    , Math.Round(v, 2, MidpointRounding.ToNegativeInfinity)
                    , Math.Round(v, 2, MidpointRounding.ToPositiveInfinity)
                    , Math.Round(v, 2, MidpointRounding.ToZero)
                    );
            };

            await foreach (var cl in GetAll())
            {
                total += cl.Total;
                totalR += cl.TotalR;
                importe += cl.SubTotal;
                importeR += cl.SubTotalR;
                traslados += cl.Traslados;
                trasladosR += cl.TrasladosR;
                retenciones += cl.Retenciones;
                retencionesR += cl.RetencionesR;

                Console.WriteLine("{0, 2} {1} {2, 18} {3,12} {4,18} {5,12}", ndx++, cl.Uuid, cl.SubTotal, cl.SubTotalR, importe, importeR);
                //Console.WriteLine("{0,58} {1,12} {2,18} {3,12}", cl.Traslados, cl.TrasladosR, traslados, trasladosR);
                //Console.WriteLine("{0,58} {1,12} {2,18} {3,12}", cl.Retenciones, cl.RetencionesR, retenciones, retencionesR);
                Console.WriteLine("{0,58} {1,12} {2,18} {3,12}", cl.Total, cl.TotalR, total, totalR);
                fn(cl.Total);
                Console.WriteLine("-------------------------------------------------------------------------------------------------------");
            }

            Console.WriteLine("=======================================================================================================");
            Console.WriteLine("{0,90} {1,12}", importe, importeR);
            Console.WriteLine("{0,90} {1,12}", traslados, trasladosR);
            Console.WriteLine("{0,90} {1,12}", retenciones, retencionesR);
            Console.WriteLine("{0,90} {1,12}", total, totalR);
        }

        private async IAsyncEnumerable<ComprobanteLigero> GetAll()
        {
            var connStr = configuration.GetConnectionString("SCTContext");
            var Pass = configuration.GetConnectionString("SCTContext.Password");

            using var conn = new Npgsql.NpgsqlConnection($"{connStr}Password={Pass}");
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = Queries.Consulta_02;
            cmd.CommandType = System.Data.CommandType.Text;
            using var rdr = await cmd.ExecuteReaderAsync();
            if (rdr.HasRows)
                while (await rdr.ReadAsync())
                {
                    yield return new ComprobanteLigero(rdr);
                }
        }
    }
}
