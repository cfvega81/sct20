using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace SCT.Pruebas.Modelos
{
    internal class ComprobanteLigero
    {
        public ComprobanteLigero()        {        }
        public ComprobanteLigero(IDataReader reader)
        {
            Uuid = reader.GetGuid(0);
            Folio = reader.GetString(1);
            SubTotal = reader.GetDecimal(2);
            SubTotalR = reader.GetDecimal(3);
            Traslados = reader.GetDecimal(4);
            TrasladosR = reader.GetDecimal(5);
            Retenciones = reader.GetDecimal(6);
            RetencionesR = reader.GetDecimal(7);
            Total = reader.GetDecimal(8);
            TotalR = reader.GetDecimal(9);
        }

        public Guid Uuid { get; set; }
        public string Folio { get; set; }
        public decimal SubTotal { get; set; }
        public decimal SubTotalR { get; set; }
        public decimal Traslados { get; set; }
        public decimal TrasladosR { get; set; }
        public decimal Retenciones { get; set; }
        public decimal RetencionesR { get; set; }
        public decimal Total { get; set; }
        public decimal TotalR { get; set; }
    }
}
