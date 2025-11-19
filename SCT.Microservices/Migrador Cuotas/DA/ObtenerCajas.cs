using Migrador_Cuotas.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Migrador_Cuotas.DA
{
    internal class ObtenerCajas
    {
        public static List<msCaja> Execute()
        {
            try
            {
                var model = new List<Model.msCaja>();
                using var conn = new System.Data.SqlClient.SqlConnection(DABase.ConnectionMSSQL);
                conn.Open();
                using var comm = new System.Data.SqlClient.SqlCommand(DABase.Query_ObtenerCajas, conn);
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
                            concepto = read.GetFieldValue<string>(5)
                        };
                        item.fecha_registro_id = ObtenerFecha.Execute(item.fecha_registro).fecha_id;
                        model.Add(item);
                    }
                }
                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
