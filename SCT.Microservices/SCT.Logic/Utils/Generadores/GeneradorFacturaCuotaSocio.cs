using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic.Utils.Generadores
{
    public class GeneradorFacturaCuotaSocio : IGeneradorFactura
    {
        List<IData> datas = new List<IData>();
        List<object> logics = new List<object>();

        private T GetData<T>() where T : IData
        {
            return (T)(from data in datas where data.GetType().IsAssignableFrom(typeof(T)) select data).FirstOrDefault();
        }

        private T GetObject<T>() 
        {
            return (T)(from logic in logics where logic.GetType().IsAssignableFrom(typeof(T)) select logic).FirstOrDefault();
        }

        public void AddData(IData data)
        {
            var tData = data.GetType();
            var method = this.GetType().GetMethod("GetData").MakeGenericMethod(tData);
            var res = method.Invoke(this, null);
            if (res == null)
                datas.Add(data);
        }

        public void AddObject(object logic)
        {
            var tLogic = logic.GetType();
            var method = this.GetType().GetMethod("GetObject").MakeGenericMethod(tLogic);
            var res = method.Invoke(this, null);
            if (res == null)
                logics.Add(logic);
        }

        public async IAsyncEnumerable<(Factura, Folio)> Generacion(GenerarFacturaModel model)
        {
            IDimensionFechaData dimensionFechaData = GetData<IDimensionFechaData>();
            ICuotaData cuotaData = GetData<ICuotaData>();
            ISocioData socioData = GetData<ISocioData>();
            IFolioData folioData = GetData<IFolioData>();
            ContableModel contable = GetObject<ContableModel>();
            var hora = DateTime.Now.TimeOfDay;
            var fechaBD = await dimensionFechaData.GetAsync(DateTime.Today);
            var cuotasBD = await cuotaData.GetAllCuotas()
                .Where(c => model.IdsFacturar.Contains(c.CuotaId))
                .ToListAsync();

            Socio socioBD = await socioData.GetAsync(cuotasBD.First().SocioId);
            var pagosBD = await cuotaData.ObtenerCuotasPagadasDetalle()
                .Where(p => model.IdsFacturar.Contains(p.CuotaId))
                .GroupBy(k => k.CuotaId)
                .ToDictionaryAsync(k => k.Key, v => v);

            var folio = await folioData.Query<Folio>().Where(e => e.Serie == contable.serieCuota).FirstOrDefaultAsync() ?? new Folio { Actual = 0, Siguiente = 1, Serie = contable.serieCuota, Descripcion = "Serie para las facturas de cuotas" };

            var factura = new Factura();
            factura.FechaRegistroId = fechaBD.DimensionFechaId;
            factura.HoraRegistro = hora;
            factura.RazonSocial = socioBD.RazonSocial;
            factura.Rfc = socioBD.Rfc;
            foreach (var cuota in cuotasBD)
            {
                var facturaCuota = new FacturaCuota();
                facturaCuota.CuotaId = cuota.CuotaId;
                facturaCuota.FechaRegistroId = fechaBD.DimensionFechaId;
                facturaCuota.HoraRegistro = hora;
                facturaCuota.PermisoId = cuota.PermisoId;
                facturaCuota.SocioId = cuota.SocioId;

                var pagos = pagosBD[cuota.CuotaId];
                var facturaDetalle = new FacturaDetalle();
                facturaDetalle.Cuota = facturaCuota;
                facturaDetalle.Cantidad = 1;
                facturaDetalle.Concepto = cuota.Concepto;
                facturaDetalle.Descuento = pagos.Sum(e => e.Descuento);
                facturaDetalle.Importe = pagos.Sum(e => e.Pagado);
                facturaDetalle.Total = facturaDetalle.Descuento + facturaDetalle.Importe;
                facturaDetalle.Impuesto = 0;
                factura.Detalle.Add(facturaDetalle);
            }
            factura.Descuentos = factura.Detalle.Sum(e => e.Descuento);
            factura.Importe = factura.Detalle.Sum(e => e.Importe);
            factura.Total = factura.Detalle.Sum(e => e.Total);

            yield return (factura, folio);
        }
    }
}
