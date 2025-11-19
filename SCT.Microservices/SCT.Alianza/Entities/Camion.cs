using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models
{

    public partial class Camion
    {
        public int CamionId { get; set; }

        public string Numero { get; set; } = null!;

        public byte Tipo { get; set; }

        public decimal Capacidad { get; set; }

        public int? SocioId { get; set; }

        public byte Estatus { get; set; }

        public string Placa { get; set; } = null!;

        public string ClaveVehicular { get; set; } = null!;
    }
}
