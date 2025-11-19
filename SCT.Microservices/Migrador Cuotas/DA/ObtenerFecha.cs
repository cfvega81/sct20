using Migrador_Cuotas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Migrador_Cuotas.DA
{
    internal class ObtenerFecha
    {
        static Dictionary<DateTime, pgFecha> fechas;

        public static Dictionary<DateTime, pgFecha> Fechas
        {
            get
            {
                fechas = fechas ?? new Dictionary<DateTime, pgFecha>();
                return fechas;
            }
        }

        public static pgFecha Execute(DateTime fecha)
        {
            if (Fechas.ContainsKey(fecha))
                return Fechas[fecha];
            try
            {
                using var conn = new Npgsql.NpgsqlConnection(DABase.ConnectionPG);
                conn.Open();
                using var comm = conn.CreateCommand();
                comm.CommandText = DABase.Query_ObtenerFecha;
                comm.CommandType = System.Data.CommandType.Text;
                comm.Parameters.Add("fecha", NpgsqlTypes.NpgsqlDbType.Date);
                comm.Prepare();
                comm.Parameters["fecha"].Value = fecha;
                using var read = comm.ExecuteReader();
                if (read.HasRows)
                {
                    while (read.Read())
                    {
                        var model = new pgFecha();
                        model.fecha_id = read.GetInt32(0);
                        model.fecha = read.GetDateTime(1);
                        Fechas.Add(fecha, model);
                    }
                    return Fechas[fecha];
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
