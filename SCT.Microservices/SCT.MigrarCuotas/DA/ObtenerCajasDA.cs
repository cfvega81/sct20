using SCT.MigrarCuotas.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SCT.MigrarCuotas.DA
{
    internal class ObtenerCajasDA
    {
        private readonly DABase dABase;
        private readonly ObtenerFechaDA obtenerFecha;
        public ObtenerCajasDA(DABase _dABase, ObtenerFechaDA _obtenerFecha) => (dABase, obtenerFecha) = (_dABase, _obtenerFecha);

        public async IAsyncEnumerable<msCaja> Execute()
        {
            using var conn = new System.Data.SqlClient.SqlConnection(dABase.ConnectionMSSQL);
            conn.Open();
            using var comm = new System.Data.SqlClient.SqlCommand(dABase.Query_ObtenerCajas, conn);
            using var read = comm.ExecuteReader();
            if (read.HasRows)
            {
                while (read.Read())
                {
                    var item = new msCaja()
                    {
                        fecha_registro = read.GetFieldValue<DateTime>(1).Date,
                        hora_registro = read.GetFieldValue<TimeSpan>(2),
                        importe = read.GetFieldValue<decimal>(4),
                        concepto = read.GetFieldValue<string>(5),
                        alianza_id = read.GetFieldValue<int>(6)
                    };
                    var fecha = await obtenerFecha.Execute(item.fecha_registro);
                    item.fecha_registro_id = fecha.fecha_id;
                    yield return item;
                }
            }
        }
    }
}
