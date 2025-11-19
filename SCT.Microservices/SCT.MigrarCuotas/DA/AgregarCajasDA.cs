using SCT.MigrarCuotas.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.MigrarCuotas.DA
{
    internal class AgregarCajasDA
    {
        private readonly DABase dABase;
        public AgregarCajasDA(DABase _dABase) => (dABase) = (_dABase);

        public async Task Execute(msCaja caja)
        {
            using var conn = new Npgsql.NpgsqlConnection(dABase.ConnectionPG);
            conn.Open();
            using var comm = conn.CreateCommand();
            comm.CommandText = dABase.Script_AgregarCaja;
            comm.CommandType = System.Data.CommandType.Text;
            comm.Parameters.Add("fecha_registro_id", NpgsqlTypes.NpgsqlDbType.Integer).Value = caja.fecha_registro_id;
            comm.Parameters.Add("hora_registro", NpgsqlTypes.NpgsqlDbType.Time).Value = caja.hora_registro;
            comm.Parameters.Add("importe", NpgsqlTypes.NpgsqlDbType.Numeric).Value = caja.importe;
            comm.Parameters.Add("concepto", NpgsqlTypes.NpgsqlDbType.Varchar).Value = caja.concepto;
            caja.caja_id = (long)await comm.ExecuteScalarAsync();
            conn.Close();
        }
    }
}

