namespace SCT.Common.Models;

public class CancelarContraReciboViajeRequest
{
    public int ContrareciboId { get; set; }
    public MotivoCancelacionModel Motivo { get; set; }
}

public class MotivoCancelacionModel
{
    public string Motivo { get; set; }
}
