using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class LogMovimiento
{
    public long LogMovimientoId { get; set; }

    public int? UsuarioId { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public int Movimiento { get; set; }

    public string Parametros { get; set; } = null!;

    public string Origen { get; set; } = null!;

    public long FechaOrigen { get; set; }

}
}