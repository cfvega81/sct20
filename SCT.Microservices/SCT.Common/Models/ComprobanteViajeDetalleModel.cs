using System;

namespace SCT.Common.Models;

public class ComprobanteViajeDetalleModel
{
}


public class ComprobanteViajeModel
{
    public Guid Uuid { get; set; }
    public string Rfc { get; set; }
    public string Placas { get; set; }
    public int SocioId { get; set; }
    public int CamionId { get; set; }

    public override string ToString()
    {
        return $"{SocioId} - {CamionId} - {Rfc} - {Placas}";
    }
}
