using Migrador_Cuotas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Migrador_Cuotas.DA
{
    internal class AgregarCajas
    {
        public async Task Execute(List<msCaja> cajas)
        {
            var sql = string.Empty;
            using var conn = new Npgsql.NpgsqlConnection(DABase.ConnectionPG);
            conn.Open();
            foreach (var item in cajas)
            {
                using var comm = conn.CreateCommand();
                comm.CommandText = sql;
                comm.Parameters.Add("concepto", NpgsqlTypes.NpgsqlDbType.Varchar).Value = item.concepto;
                comm.ExecuteNonQuery();
            }
            conn.Close();
        }
    }
}

