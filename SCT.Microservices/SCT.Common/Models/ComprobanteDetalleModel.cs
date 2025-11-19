using System.Collections.Generic;
using SCT.Common.Entities;

namespace SCT.Common.Models;

public class ComprobanteDetalleModel
{
	public Comprobante Comprobante { get; set; }

	public ComprobantePago Pago { get; set; }

	public TipoDocumento TipoDocumento { get; set; }

	public dynamic CFDI { get; set; }

	public List<ComprobanteCuota> Cuotas { get; set; }

	public List<ComprobanteViaje> Viajes { get; set; }
}
