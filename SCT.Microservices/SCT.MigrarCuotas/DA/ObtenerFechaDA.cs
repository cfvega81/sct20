using SCT.MigrarCuotas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.MigrarCuotas.DA
{
    internal class ObtenerFechaDA
    {
        private readonly DABase dABase;
        public ObtenerFechaDA(DABase _dABase) => (dABase) = (_dABase);


        static Dictionary<DateTime, pgFecha> fechas;

        public static Dictionary<DateTime, pgFecha> Fechas
        {
            get
            {
                fechas = fechas ?? new Dictionary<DateTime, pgFecha>();
                return fechas;
            }
        }

        public async Task<pgFecha> Execute(DateTime fecha)
        {
            if (Fechas.ContainsKey(fecha))
                return Fechas[fecha];
            try
            {
                using var conn = new Npgsql.NpgsqlConnection(dABase.ConnectionPG);
                conn.Open();
                using var comm = conn.CreateCommand();
                comm.CommandText = dABase.Query_ObtenerFecha;
                comm.CommandType = System.Data.CommandType.Text;
                comm.Parameters.Add("fecha", NpgsqlTypes.NpgsqlDbType.Date);
                comm.Prepare();
                comm.Parameters["fecha"].Value = fecha;
                using var read = await comm.ExecuteReaderAsync();
                if (read.HasRows)
                {
                    while (await read.ReadAsync())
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
