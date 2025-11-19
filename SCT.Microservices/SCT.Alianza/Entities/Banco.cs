using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models
{

    public partial class Banco
    {
        public int BancoId { get; set; }

        public string Descripcion { get; set; } = null!;

        public byte Estatus { get; set; }

        public byte[] UltimaAct { get; set; } = null!;
    }
}
