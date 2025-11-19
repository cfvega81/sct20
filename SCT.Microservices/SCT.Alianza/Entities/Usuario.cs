using System;
using System.Collections.Generic;

namespace SCT.Alianza.Models{

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string NombreCompleto { get; set; } = null!;

    public bool? Bloqueado { get; set; }

    public byte Rol { get; set; }

    public long FechaAlta { get; set; }

    public long? FechaBaja { get; set; }

    public long FechaUltimaActivacion { get; set; }

}
}