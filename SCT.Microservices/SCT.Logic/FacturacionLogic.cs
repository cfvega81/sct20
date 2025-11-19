using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Logic.Utils.Generadores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic
{
    public class FacturacionLogic : IFacturacionLogic
    {
        private readonly ILogger<FacturacionLogic> logger;
        private readonly IFacturacionData facturacionData;
        private readonly IFolioData folioData;
        private readonly ICuotaData cuotaData;
        private readonly ISocioData socioData;
        private readonly ISettingLogic settingLogic;
        private readonly IDimensionFechaData dimensionFechaData;

        public FacturacionLogic(ILogger<FacturacionLogic> logger, IFacturacionData facturacionData, IFolioData folioData, ICuotaData cuotaData, ISocioData socioData, ISettingLogic settingLogic, IDimensionFechaData dimensionFechaData)
        {
            folioData.SetContext(facturacionData);
            cuotaData.SetContext(facturacionData);
            socioData.SetContext(facturacionData);
            socioData.SetContext(facturacionData);
            dimensionFechaData.SetContext(facturacionData);

            this.logger = logger;
            this.facturacionData = facturacionData;
            this.folioData = folioData;
            this.cuotaData = cuotaData;
            this.socioData = socioData;
            this.settingLogic = settingLogic;
            this.dimensionFechaData = dimensionFechaData;
        }

        static IGeneradorFactura ObtenerGeneradorFactura(TipoFacturacion tipo, Cardinalidad cardinalidad) =>
            (tipo, cardinalidad) switch
            {
                (TipoFacturacion.Cuotas, Cardinalidad.Uno) => new GeneradorFacturaCuotaSocio(),
                (TipoFacturacion.Cuotas, Cardinalidad.Muchos) => new GeneradorFacturaCuotaSocios(),
                (TipoFacturacion.Viajes, Cardinalidad.Uno) => new GeneradorFacturaViajeCliente(),
                (TipoFacturacion.Viajes, Cardinalidad.Muchos) => new GeneradorFacturaViajeClientes(),
                _ => null
            };

        public async Task<GenericResponse<GenerarFacturaResponse>> GenerateAsync(GenerarFacturaModel model, string token)
        {
            GenerarFacturaResponse response = new GenerarFacturaResponse();
            try
            {
                var contable = await settingLogic.ObtenerContable();
                facturacionData.Begin();

                logger.LogInformation("Inicia facturación de cuota");
                List<Factura> facturas = new List<Factura>();

                IGeneradorFactura generador = ObtenerGeneradorFactura(model.Tipo, model.Cardinalidad);

                generador.AddObject(contable);
                generador.AddData(dimensionFechaData);
                generador.AddData(cuotaData);
                generador.AddData(socioData);
                generador.AddData(folioData);

                await foreach (var (factura, folio) in generador.Generacion(model))
                {
                    folio.Actual++;
                    folio.Siguiente++;
                    factura.Folio = $"F{folio.Actual.ToString().PadLeft(7, '0')}-{folio.Serie}";
                    factura.Token = token;
                    factura.Detalle = factura.Detalle.Select(detalle =>
                    {
                        detalle.Cuota.Token = token;
                        return detalle;
                    }).ToList();
                    facturas.Add(factura);
                    await folioData.SaveAsync(folio, folio.Serie);
                }

                await facturacionData.RegisterManyAsync(facturas);

                var facturaDetalles = facturas.SelectMany(factura =>
                {
                    factura.Detalle = factura.Detalle.Select(detalle =>
                    {
                        detalle.FacturaId = factura.FacturaId;
                        return detalle;
                    }).ToList();
                    return factura.Detalle;
                }).ToList();
                await facturacionData.RegisterManyAsync(facturaDetalles);

                var facturaImpuestos = facturaDetalles.SelectMany(facturaDetalle =>
                {
                    facturaDetalle.Impuestos = facturaDetalle.Impuestos.Select(impuesto =>
                    {
                        impuesto.FacturaId = facturaDetalle.FacturaId;
                        impuesto.FacturaDetalleId = facturaDetalle.FacturaDetalleId;
                        return impuesto;
                    }).ToList();
                    return facturaDetalle.Impuestos;
                }).ToList();
                await facturacionData.RegisterManyAsync(facturaImpuestos);

                var facturaCuotas = facturaDetalles.Select(facturaDetalle =>
                {
                    facturaDetalle.Cuota.FacturaId = facturaDetalle.FacturaId;
                    facturaDetalle.Cuota.FacturaDetalleId = facturaDetalle.FacturaDetalleId;
                    return facturaDetalle.Cuota;
                }).ToList();
                await facturacionData.RegisterManyAsync(facturaCuotas);

                facturacionData.Commit();
            }
            catch (Exception ex)
            {
                facturacionData.Rollback();
                logger.LogError(ex, "Error al facturar cuota");
            }
            logger.LogInformation("Termina facturación de cuota");
            return new GenericResponse<GenerarFacturaResponse>
            {
                Data = response,
                Status = true,
                Message = "Cuota(s) facturada(s) con éxito"
            };
        }
    }
}
