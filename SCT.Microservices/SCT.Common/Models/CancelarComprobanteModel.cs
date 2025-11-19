using System;

namespace SCT.Common.Models;

/// <summary>
/// Recordar agrupar las cancelaciones por emisor.
/// </summary>
public class CancelarComprobanteModel
{
    public string RfcEmisor { get; set; }
    public CancelarComprobanteDetalleModel[] Detalle{ get; set; }
    public string Motivo { get; set; }
    public string MotivoCancelacion { get; set; }
}

public class CancelarComprobanteDetalleModel
{
    public Guid Uuid { get; set; }
    public string Folio { get; set; }
    public string RazonSocial { get; set; }
    public string Rfc { get; set; }

}
