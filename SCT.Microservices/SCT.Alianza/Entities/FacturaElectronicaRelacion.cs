using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class FacturaElectronicaRelacion
{
    public int Id { get; set; }

    public int FacturaId { get; set; }

    public int FacturaIdPadre { get; set; }

    public byte TipoRelacion { get; set; }

    public byte[] UltimaAct { get; set; } = null!;

}
}