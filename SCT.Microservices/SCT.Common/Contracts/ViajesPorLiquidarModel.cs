using System;

namespace SCT.Common.Contracts
{
    public class ViajesPorLiquidarModel
    {
        public Guid uuid_factura { get; set; }
        public string folio_factura { get; set; }
        public Guid uuid_pago { get; set; }
        public string folio_pago { get; set; }
        public int pago_id { get; set; }
        public int cliente_id { get; set; }
        public int socio_id { get; set; }
        public int viaje_id { get; set; }
        public DateTime fecha_pago { get; set; }
        public decimal pago_sub_total { get; set; }
        public decimal pago_traslados { get; set; }
        public decimal pago_retenciones { get; set; }
        public decimal pago_total { get; set; }
        public decimal factura_total { get; set; }
    }
}
