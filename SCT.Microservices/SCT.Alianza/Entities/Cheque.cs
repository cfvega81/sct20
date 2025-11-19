using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Cheque
{
    public int ChequeId { get; set; }

    public string ChequeFolio { get; set; } = null!;

    public string NumeroCheque { get; set; } = null!;

    public long FechaExpedicion { get; set; }

    public long? FechaEntrega { get; set; }

    public decimal Cantidad { get; set; }

    public string CantidadEnLetra { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public bool Impreso { get; set; }

    public string Banco { get; set; } = null!;

    public byte Estatus { get; set; }

}
}