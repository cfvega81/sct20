using SCT.Common.Contracts;
using SCT.Common.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SCT.Logic.Generadores
{
    internal class LiquidacionSinNC : GeneradorLiquidacionAbstract
    {
        public LiquidacionSinNC(ISCTData data) : base(data) { }

        protected override async Task<LiquidacionComprobanteDetalle> Execute(LiquidacionComprobanteDetalle liqcomdet, ViajesPorLiquidarModel viajeXliq, Dictionary<int, List<LiquidacionDeduccion>> dicLiqDed, decimal traslados, decimal retenciones)
        {
            return liqcomdet;
        }
    }
}
