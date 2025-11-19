using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Contracts;

public interface IProcesadorPago
{
    Task Pagar(ComprobanteAbstract comprobante, List<PagoModel> pagos, DateTime fecha, DimensionFecha fechaInfo, string token);
}
