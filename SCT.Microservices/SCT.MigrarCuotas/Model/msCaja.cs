using Microsoft.AspNetCore.Mvc.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SCT.MigrarCuotas.Model
{
    internal class msCaja
    {
        public long caja_id { get; set; }
        public DateTime fecha_registro { get; set; }
        public int fecha_registro_id { get; set; }
        public TimeSpan hora_registro { get; set; }
        public string token { get; set; }
        public decimal importe { get; set; }
        public string concepto { get; set; }
        public int alianza_id { get; set; }
    }

    internal class msCuota
    {
        public int cuota_id { get; set; }
        public int folio { get; set; }
        public string serie { get; set; }
        public int permiso_id { get; set; }
        public int socio_id { get; set; }
        public int fecha_registro_id { get; set; }
        public TimeSpan hora_registro { get; set; }
        public string concepto { get; set; }
        public int tipo_cuota { get; set; }
        public decimal importe{ get; set; }
        public int estatus { get; set; }
        public string token { get; set; }
        public int alianza_id{ get; set; }
    }
}
