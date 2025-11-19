using System;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Banco
{
    public int BancoId { get; set; }
    public string Nombre { get; set; }
    public string Cuenta { get; set; }
    public Estatus Estatus { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? SuspendedOn { get; set; }
    public string TokenCreate { get; set; }
    public string LastTokenUpdate { get; set; }
    public Session Creator { get; set; }
    public Session LastUpdater { get; set; }

}
