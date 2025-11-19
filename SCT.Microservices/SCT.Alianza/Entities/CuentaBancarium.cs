using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class CuentaBancarium
{
    public int CuentaBancariaId { get; set; }

    public string Descripcion { get; set; } = null!;

    public string NoCuenta { get; set; } = null!;

    public int BancoId { get; set; }

    public byte Estatus { get; set; }

    public byte[] UltimaAct { get; set; } = null!;

}
}