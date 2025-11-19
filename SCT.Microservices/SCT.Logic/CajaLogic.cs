using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic
{
    public class CajaLogic : ICajaLogic
    {
        private readonly ILogger<CajaLogic> logger;
        private readonly ISCTData data;

        public CajaLogic(ILogger<CajaLogic> logger, ISCTData data)
        {
            this.logger = logger;
            this.data = data;
        }

        public async Task<PaginatedResponse<CajaPaginated>> GetPaginatedAsync(PaginatedRequest request)
        {
            return await data.ObtenerCajasPaginadasAsync(request);
        }

        public async Task<decimal> ObtenerSaldoCajaAsync()
        {
            try
            {
                return await data.Query<Caja>().SumAsync(e => e.Importe);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al obtener el saldo de caja");
                throw ex;
            }
        }

        public async Task RegistrarMovimientoAsync(Caja caja)
        {
            var saldo = await ObtenerSaldoCajaAsync();
            if (saldo + caja.Importe < 0)
            {
                throw new Exception("No se puede registrar el movimiento por que excede el saldo registrado en la caja");
            }
            var fecha = DateTime.Now;
            var fechaInfo = await data.ObtenerFechaAsync(DateTime.Today);
            caja.FechaRegistroId = fechaInfo.DimensionFechaId;
            caja.HoraRegistro = fecha.TimeOfDay;
            await data.GuardarCajaAsync(caja);
        }
    }
}
