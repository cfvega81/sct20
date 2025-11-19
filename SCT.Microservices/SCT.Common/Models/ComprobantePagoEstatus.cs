namespace SCT.Common.Models;

public enum ComprobantePagoEstatus
{
	Pagado = 1,
	ComprobanteCancelado = 2,
	PagoCancelado = 3,
	ComprobanteEnProcesoCancelacion = 4,
	SinPago = 5
}

public enum ComprobantePagoModelEstatus
{
    PagoConError = 0,
    Pagado = 1,
    PagadoParcialmente = 2,
    SinPago = 3
}
