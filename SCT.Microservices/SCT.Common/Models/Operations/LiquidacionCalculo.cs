using System;
using System.Collections.Generic;

namespace SCT.Common.Models.Operations
{
    public class LiquidacionCalculoMalla
    {
        public int pago_id { get; set; }
        public int socio_id { get; set; }
        public int viaje_id { get; set; }
        //public int nota_id { get; set; }
        public Guid factura { get; set; }
        public Guid pago { get; set; }
        public string f_factura { get; set; }
        public string f_pago { get; set; }
        public decimal t_factura { get; set; }
        public decimal t_pago { get; set; }
        public decimal t_viaje { get; set; }
        public decimal p_viaje { get; set; }
        public decimal p_pago { get; set; }

        public decimal nc { get; set; }
        public decimal t_pagos_nc { get; set; }
        public decimal t_pago_calc { get; set; }
        public decimal t_pago_real { get; set; }
    }

    public class LiquidacionCalculoNC
    {
        public decimal Importe { get; set; }
        //public int NotaCredito { get; set; }
        //public decimal Porcentaje { get; set; }
        //public decimal Aplicado { get; set; }
    }
}
