using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class SociosPorFactura
{
    public DateTime? Fecha { get; set; }

    public string Folio { get; set; } = null!;

    public string NombreCliente { get; set; } = null!;

    public decimal SubTotal { get; set; }

    public decimal Iva { get; set; }

    public decimal RetIva { get; set; }

    public decimal Neto { get; set; }

    public string NombreCoordinado { get; set; } = null!;

    public decimal? SubTotalC { get; set; }

    public decimal? IvaC { get; set; }

    public decimal? RetIvaC { get; set; }

    public decimal? NetoC { get; set; }
}
}