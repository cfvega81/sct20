using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SCT.Common;
using SCT.Common.Contracts;
using ent = SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Operaciones;
using SCT.CFDI.Models.v4_0;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0CuotaAdministrativa : ProcesadorComprobanteCuotaBase
    {
        public ProcesadorComprobante4_0CuotaAdministrativa(ISCTData data)
        {
            TipoDocumento = TipoDocumento.CuotaAdministrativa;
            Cardinalidad = Common.Models.Cardinalidad.Uno;
            this.data = data;
        }

        public async override IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarComprobanteModel modelito, ContableModel contable, GeneralesModel generales, string token)
        {
            DateTime fecha = DateTime.Now;
            ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
            ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("cuota_4_0")).Data.RootElement.GetRawText());
            var regimen_fiscal_socio = data.Query<ent.Socio>().Where(e => e.SocioId == modelito.Liquidacion.SocioId).Select(e => e.RegimenFiscal).First();

            ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(Constants.FOLIO_CUOTA_ADMINISTRATIVA, token, "Serie para las cuotas administrativas");

            var model = modelito;
            {
                var deducciones = model.Liquidacion.Comprobantes.SelectMany(e => e.Deducciones.Where(f => f.Descripcion == Constants.CUOTA.ADMINISTRATIVA_DESCRIPCION));

                Comprobante comprobante = new Comprobante()
                {
                    Serie = folio.Serie,
                    Folio = folio.Folio.ToString(),
                    Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                    FormaPago = model.DatosComprobante.FormaPago,
                    CondicionesDePago = model.DatosComprobante.CondicionesDePago,
                    Moneda = model.DatosComprobante.Moneda,
                    TipoCambio = 1.ToString(),
                    TipoDeComprobante = Constants.CFDI.VER_4_0.TDC.INGRESO,
                    Exportacion = Constants.CFDI.VER_4_0.EXPORTACION_NO_APLICA,
                    MetodoPago = model.DatosComprobante.MetodoPago,
                    LugarExpedicion = generales.CodigoPostal,
                    Emisor = new Emisor
                    {
                        RegimenFiscal = generales.RegimenFiscal,
                        Nombre = generales.RazonSocial,
                        Rfc = generales.Rfc
                    },
                    Receptor = new Receptor
                    {
                        Rfc = model.Liquidacion.Datos.Rfc,
                        Nombre = model.Liquidacion.Datos.RazonSocial,
                        DomicilioFiscalReceptor = model.Liquidacion.Datos.Cp,
                        RegimenFiscalReceptor = regimen_fiscal_socio,
                        UsoCFDI = model.DatosComprobante.UsoCFDI
                    },
                    Conceptos = new Conceptos()
                };
                
                var operation = new CalcularSaldoCuotaOperation(new Common.Models.Operations.CalcularContrareciboViajeModel
                {
                    SubTotal = deducciones.Sum(f => f.Importe),
                    Descuento = 0
                }, data);

                comprobante.Saldo = await operation.Execute();
                comprobante.ComprobanteImpuestos = comprobante.Saldo.Retenciones.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }).ToList();
                comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Traslados.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }));

                comprobante.Liquidaciones.Add(new ent.ComprobanteLiquidacion
                {
                    FechaRegistroId = fechaInfo.DimensionFechaId,
                    HoraRegistro = fecha.TimeOfDay,
                    Liquidacion = model.Liquidacion,
                    Token = token
                });

                List<Concepto> conceptos = new List<Concepto>();
                foreach (var deduccion in from e in deducciones group e by e.Descripcion)
                {
                    var valorUnitario = deduccion.Sum(e => e.Importe);
                    Concepto concepto = new Concepto
                    {
                        ClaveProdServ = configuracion.ClaveProdServ,
                        Cantidad = 1M.ToCantidad(),
                        ClaveUnidad = configuracion.ClaveUnidad,
                        Unidad = configuracion.Unidad,
                        Descripcion = deduccion.Key,
                        ValorUnitario = valorUnitario.ToImporte(),
                        Importe = valorUnitario.ToImporte(),
                        Descuento = "0",
                        ObjetoImp = Constants.CFDI.VER_4_0.OBJETO_IMP_NO
                    };
                    conceptos.Add(concepto);
                }
                comprobante.Conceptos.Concepto = conceptos.ToArray();
                comprobante.SubTotal = comprobante.Conceptos.Concepto.Sum(c => c.Importe.ToDecimal()).ToImporteMXN();
                comprobante.Descuento = comprobante.Conceptos.Concepto.Sum(c => c.Descuento.ToDecimal()).ToImporteMXN();
                comprobante.Total = comprobante.Conceptos.Concepto.Sum(c => c.Importe.ToDecimal()).ToImporteMXN();
                comprobante.Sello = string.Empty;
                comprobante.Certificado = string.Empty;
                comprobante.NoCertificado = string.Empty;
                yield return (comprobante, fecha, fechaInfo, folio);
            }
        }
    }
}
