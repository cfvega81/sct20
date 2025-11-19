using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Migrador_Cuotas.Model
{
    internal class msCaja
    {
        public int caja_id { get; set; }
        public DateTime fecha_registro { get; set; }
        public int fecha_registro_id { get; set; }
        public TimeSpan hora_registro { get; set; }
        public string token { get; set; }
        public decimal importe { get; set; }
        public string concepto { get; set; }

        //public Npgsql.NpgsqlParameter[] GetParameter()
        //{
        //    return new Npgsql.NpgsqlParameter[]
        //    {
        //        new Npgsql.NpgsqlParameter("fecha_registro_d")
        //    };
        //}
    }
}
