using System;

namespace SCT.Common.Models.Data
{
    public class FnProcesoLiquidacionModel
    {
        public Guid uuid { get; set; }
        public int viaje { get; set; }
        public decimal total { get; set; }
        public decimal t_viaje { get; set; }
        public decimal p_viaje { get; set; }
        public decimal descuento { get; set; }
        public decimal nc { get; set; }
        public decimal pagado { get; set; }
        public decimal pagado1 { get; set; }
        public decimal pagado2 { get; set; }
        public decimal pagado3 { get; set; }
        public decimal pagado4 { get; set; }
        public decimal pagado5 { get; set; }
        public decimal menos_merma { get; set; }
        public decimal debe_pagar1 { get; set; }
        public decimal boveda1 { get; set; }
        public decimal menos_boveda1 { get; set; }
        public decimal debe_pagar2 { get; set; }
        public decimal boveda2 { get; set; }
        public decimal menos_boveda2 { get; set; }
        public decimal debe_pagar3 { get; set; }
        public decimal boveda3 { get; set; }
        public decimal menos_boveda3 { get; set; }
        public decimal debe_pagar4 { get; set; }
        public decimal boveda4 { get; set; }
        public decimal menos_boveda4 { get; set; }
        public decimal debe_pagar5 { get; set; }
        public decimal boveda5 { get; set; }
        public decimal debe_pagar_total { get; set; }
        public decimal porcentaje_pagar1 { get; set; }
        public decimal porcentaje_pagar2 { get; set; }
        public decimal porcentaje_pagar3 { get; set; }
        public decimal porcentaje_pagar4 { get; set; }
        public decimal porcentaje_pagar5 { get; set; }
        public decimal porcentaje_merma { get; set; }
    }
}
