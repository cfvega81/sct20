using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Sesion
{
    public int SesionId { get; set; }

    public int UsuarioId { get; set; }

    public string Token { get; set; } = null!;

    public DateTime FechaInicioSesion { get; set; }

    public DateTime FechaUltimaActividad { get; set; }

}
}