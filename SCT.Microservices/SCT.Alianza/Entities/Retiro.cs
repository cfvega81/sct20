using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Retiro
{
    public int RetiroId { get; set; }

    public int CuentaBancariaId { get; set; }

    public int BancoId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Cantidad { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string CantidadLetra { get; set; } = null!;

    public string NumeroCheque { get; set; } = null!;

    public byte Estatus { get; set; }

    public byte[] UltimaAct { get; set; } = null!;

}
}