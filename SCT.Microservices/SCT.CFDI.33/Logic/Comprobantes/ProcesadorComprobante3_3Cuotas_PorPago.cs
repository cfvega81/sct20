using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using ent = SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SCT.CFDI.Models.v3_3;
using SCT.Common;
using SCT.Common.Operaciones;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace SCT.CFDI._33.Logic.Comprobantes
{
    public class ProcesadorComprobante3_3Cuotas_PorPago : ProcesadorComprobanteBase
    {
        public ProcesadorComprobante3_3Cuotas_PorPago(ISCTData data)
        {
            TipoDocumento = TipoDocumento.Cuotas;
            Cardinalidad = Common.Models.Cardinalidad.Uno;
            ModoFacturacion = Common.Models.ModoFacturacion.FacturaCuotas;
            this.data = data;
        }

        public async Task<IEnumerable<IGrouping<ent.Socio, ItemCuotaComprobante>>> ObtenerCuotas(GenerarComprobanteModel model, ISCTData data)
        {
            var qC = from cpd in data.ObtenerCuotasPagadasDetalle()
                     join c in data.Query<ent.Cuota>() on cpd.CuotaId equals c.CuotaId
                     join s in data.Query<ent.Socio>() on c.SocioId equals s.SocioId
                     where model.IdsParaTimbrar.Contains(c.CuotaId)
                     select new
                     {
                         s,
                         c,
                         cpd = new CuotaPagadaDetalleSinComprobanteModel
                         {
                             Concepto = cpd.Concepto,
                             CuotaId = cpd.CuotaId,
                             Descuento = cpd.Descuento,
                             Fecha = cpd.Fecha,
                             FechaId = cpd.FechaId,
                             IdPago = cpd.IdPago,
                             Importe = cpd.Importe,
                             Numero = cpd.Numero,
                             Pagado = cpd.Pagado,
                             PermisoId = cpd.PermisoId,
                             PorPagar = cpd.PorPagar,
                             SocioId = cpd.SocioId
                         }
                     };
            return (await qC.ToListAsync()).GroupBy(k => k.s, v => new ItemCuotaComprobante { Cuota = v.c, CuotaPagada = v.cpd });
        }

        public override async IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            DateTime fecha = DateTime.Now;
            ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
            ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("cuota_3_3")).Data.RootElement.GetRawText());
            var registros = await ObtenerCuotas(model, data);
            foreach (var reg in registros)
            {
                ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.serieCuota, token, "Serie para las facturas de cuotas");
                ent.Socio socioInfo = reg.Key;
                Comprobante comprobante = new Comprobante()
                {
                    Serie = folio.Serie,
                    Folio = folio.Folio.ToString(),
                    Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                    FormaPago = model.DatosComprobante.FormaPago,
                    CondicionesDePago = model.DatosComprobante.CondicionesDePago,
                    Moneda = model.DatosComprobante.Moneda,
                    TipoCambio = 1.ToString(),
                    TipoDeComprobante = Constants.CFDI.VER_3_3.TDC.INGRESO,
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
                        Rfc = socioInfo.Rfc,
                        Nombre = socioInfo.RazonSocial,
                        UsoCFDI = model.DatosComprobante.UsoCFDI
                    },
                    Conceptos = new Conceptos()
                };

                var operation = new CalcularSaldoCuotaOperation(new Common.Models.Operations.CalcularContrareciboViajeModel
                {
                    SubTotal = reg.Select(e => e.CuotaPagada).Sum(e => e.Importe),
                    Descuento = reg.Select(e => e.CuotaPagada).Sum(e => e.Descuento)
                }, data);
                comprobante.Saldo = await operation.Execute();
                comprobante.ComprobanteImpuestos = new List<ent.ComprobanteImpuesto>();
                comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Retenciones.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }));
                comprobante.ComprobanteImpuestos.AddRange(comprobante.Saldo.Traslados.Select(e =>
                {
                    return new ent.ComprobanteImpuesto
                    {
                        Impuesto = e.Impuesto,
                        TasaOCuota = e.TasaOCuota,
                        TipoImpuesto = e.TipoImpuesto
                    };
                }));

                List<Concepto> conceptos = new List<Concepto>();
                foreach (IGrouping<ent.Cuota, CuotaPorPagarModel> r2 in from e in reg group e.CuotaPagada by e.Cuota)
                {
                    ent.Cuota cuota = r2.Key;
                    comprobante.Cuotas.Add(new ent.ComprobanteCuota
                    {
                        CuotaId = cuota.CuotaId,
                        FechaRegistroId = fechaInfo.DimensionFechaId,
                        HoraRegistro = fecha.TimeOfDay,
                        PermisoId = cuota.PermisoId,
                        SocioId = cuota.SocioId,
                        Token = token
                    });
                    List<CuotaPorPagarModel> pagos = r2.ToList();
                    decimal valorUnitario = pagos.Sum((CuotaPorPagarModel p) => p.Importe);
                    decimal descuento = pagos.Sum((CuotaPorPagarModel p) => p.Descuento);
                    Concepto concepto = new Concepto
                    {
                        ClaveProdServ = configuracion.ClaveProdServ,
                        Cantidad = 1m.ToCantidad(),
                        ClaveUnidad = configuracion.ClaveUnidad,
                        Unidad = configuracion.Unidad,
                        Descripcion = cuota.Concepto,
                        ValorUnitario = valorUnitario.ToImporte(),
                        Importe = valorUnitario.ToImporte(),
                        Descuento = descuento.ToImporte()
                    };
                    IEnumerable<ConceptoTraslado> qImpT = configuracion.Traslados.Select(delegate (ConfiguracionComprobanteImpuesto t)
                    {
                        decimal tasaOCuota2 = t.TasaOCuota;
                        decimal num2 = ((t.Tipo == TipoImpuesto.Cuota) ? tasaOCuota2 : (valorUnitario * (tasaOCuota2 / 100m)));
                        return new ConceptoTraslado
                        {
                            Base = valorUnitario.ToCantidad(),
                            Impuesto = t.ClaveImpuesto,
                            TipoFactor = t.Tipo.ToString(),
                            Importe = num2.ToImporte(),
                            TasaOCuota = tasaOCuota2.ToCantidad()
                        };
                    });
                    IEnumerable<ConceptoRetencion> qImpR = configuracion.Retenciones.Select(delegate (ConfiguracionComprobanteImpuesto r)
                    {
                        decimal tasaOCuota = r.TasaOCuota;
                        decimal num = ((r.Tipo == TipoImpuesto.Cuota) ? tasaOCuota : (valorUnitario * (tasaOCuota / 100m)));
                        return new ConceptoRetencion
                        {
                            Base = valorUnitario.ToCantidad(),
                            Impuesto = r.ClaveImpuesto,
                            TipoFactor = r.Tipo.ToString(),
                            Importe = num.ToImporte(),
                            TasaOCuota = tasaOCuota.ToCantidad()
                        };
                    });
                    if (qImpR.Any() || qImpT.Any())
                    {
                        concepto.Impuestos = new ConceptoImpuestos();
                    }
                    if (qImpT.Any())
                    {
                        concepto.Impuestos.Traslados = new ConceptoTraslados
                        {
                            Traslado = qImpT.ToArray()
                        };
                    }
                    if (qImpR.Any())
                    {
                        concepto.Impuestos.Retenciones = new ConceptoRetenciones
                        {
                            Retencion = qImpR.ToArray()
                        };
                    }
                    conceptos.Add(concepto);
                }
                comprobante.Conceptos.Concepto = conceptos.ToArray();
                
                var retenciones = comprobante.Conceptos.Concepto
                    .Where(e => e.Impuestos != null && e.Impuestos.Retenciones != null)
                    .SelectMany(c => c.Impuestos.Retenciones.Retencion)
                    .GroupBy(k => k.Impuesto, v => v);

                var traslados = comprobante.Conceptos.Concepto
                    .Where(e => e.Impuestos != null && e.Impuestos.Traslados != null)
                    .SelectMany(c => c.Impuestos.Traslados.Traslado)
                    .GroupBy(k => new { k.Impuesto, k.TipoFactor, k.TasaOCuota }, v => v);

                if (traslados.Any() || retenciones.Any())
                {
                    comprobante.Impuestos = new Impuestos();
                }
                if (retenciones.Any())
                {
                    comprobante.Impuestos.Retenciones = new Retenciones
                    {
                        Retencion = retenciones.Select((IGrouping<string, ConceptoRetencion> r) => new Retencion
                        {
                            Impuesto = r.Key,
                            Importe = r.Sum((ConceptoRetencion e) => e.Importe.ToDecimal()).ToImporte()
                        }).ToArray()
                    };
                }
                if (traslados.Any())
                {
                    comprobante.Impuestos.Traslados = new Traslados
                    {
                        Traslado = traslados.Select(t => new Traslado
                        {
                            Importe = t.Sum((ConceptoTraslado e) => e.Importe.ToDecimal()).ToImporte(),
                            Impuesto = t.Key.Impuesto,
                            TipoFactor = t.Key.TipoFactor,
                            TasaOCuota = t.Key.TasaOCuota
                        }).ToArray()
                    };
                }
                if (traslados.Any() || retenciones.Any())
                {
                    comprobante.Impuestos.TotalImpuestosRetenidos = comprobante.Impuestos.Retenciones?.Retencion.Sum((Retencion e) => e.Importe.ToDecimal()).ToImporte() ?? "0.00";
                    comprobante.Impuestos.TotalImpuestosTrasladados = comprobante.Impuestos.Traslados?.Traslado.Sum((Traslado e) => e.Importe.ToDecimal()).ToImporte() ?? "0.00";
                }
                comprobante.SubTotal = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal()).ToImporte();
                comprobante.Descuento = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Descuento.ToDecimal()).ToImporte();
                comprobante.Total = comprobante.Conceptos.Concepto.Sum((Concepto c) => c.Importe.ToDecimal() - c.Descuento.ToDecimal() + comprobante.Impuestos.TotalImpuestosTrasladados.ToDecimal() - comprobante.Impuestos.TotalImpuestosRetenidos.ToDecimal()).ToImporte();
                comprobante.Sello = string.Empty;
                comprobante.Certificado = string.Empty;
                comprobante.NoCertificado = string.Empty;
                yield return (comprobante, fecha, fechaInfo, folio);
            }

        }
    }
}
