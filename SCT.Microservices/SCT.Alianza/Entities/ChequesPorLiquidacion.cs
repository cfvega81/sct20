using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models
{

    public partial class ChequesPorLiquidacion
    {
        public long? FechaGeneracion { get; set; }

        public string RazonSocial { get; set; } = null!;

        public string LiquidacionFolio { get; set; } = null!;

        public string NumeroCheque { get; set; } = null!;

        public string Banco { get; set; } = null!;

        public decimal Cantidad { get; set; }

        public string? Facturas { get; set; }
    }
}
