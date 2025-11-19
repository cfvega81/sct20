using System;

namespace SCT.Common.Models.Pagination;

public class BancoPaginated
{
    public int BancoId { get; set; }
    public string Nombre { get; set; }
    public string Cuenta { get; set; }
    public Estatus Estatus { get; set; }
}

public class ComprobanteConfigModel
{
    public Guid uuid { get; set; }
    public bool es_carta_porte { get; set; }
    public int viajes { get; set; }
    public int socios { get; set; }
    public int pagos { get; set; }
    public int notas { get; set; }
}
