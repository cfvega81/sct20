using SCT.CFDI;
using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Linq;
using System.Collections.Generic;
using ent = SCT.Common.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using SCT.CFDI.Models.Complementos.v2_0;

namespace SCT.Logic.Comprobantes
{
    public class ProcesadorComprobantePago4_0 : ProcesadorComprobantePagoBase
    {
        public ProcesadorComprobantePago4_0(ISCTData data)
        {
            Version = Constants.CFDI.VER_4_0.VER;
            this.data = data;
        }

        public override async IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, List<PagoModel>, ent.FolioDetalle)> Pagar(ent.Comprobante[] comprobantes, RegistrarDistribucionModel[] distribuciones, ContableModel contable, GeneralesModel generales, string token)
        {
            DateTime fecha = DateTime.Now;

            ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.seriePagoViaje, token, "Serie para los pagos de facturas de viaje");
            ent.DimensionFecha fechaRegistro = await data.ObtenerFechaAsync(fecha.Date);
            var uuid_cliente = comprobantes.Select(e => e.UUID).FirstOrDefault();
            var cliente = (from c in data.Query<ent.Comprobante>()
                           join v in data.Query<ent.ComprobanteViaje>() on c.UUID equals v.UUID
                           where c.UUID == uuid_cliente
                           select v.Cliente).FirstOrDefault();

            Comprobante comprobantePago = new Comprobante
            {
                Serie = folio.Serie,
                Folio = folio.Folio.ToString(),
                Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                SubTotal = Constants.ZERO,
                Moneda = Constants.CFDI.VER_4_0.TDC.PAGO_MONEDA,
                Total = Constants.ZERO,
                TipoDeComprobante = Constants.CFDI.VER_4_0.TDC.PAGO,
                Exportacion = Constants.CFDI.VER_4_0.EXPORTACION_NO_APLICA,
                LugarExpedicion = generales.CodigoPostal,
                Emisor = new Emisor
                {
                    RegimenFiscal = generales.RegimenFiscal,
                    Nombre = generales.RazonSocial,
                    Rfc = generales.Rfc
                },
                Receptor = new Receptor
                {
                    Rfc = cliente.Rfc,
                    Nombre = cliente.RazonSocial,
                    DomicilioFiscalReceptor = cliente.Cp,
                    RegimenFiscalReceptor = cliente.RegimenFiscal,
                    UsoCFDI = Constants.CFDI.VER_4_0.TDC.PAGO_USO_CFDI
                },
                Conceptos = new Conceptos(),
                Complemento = new Complemento_Normal()
            };

            var concepto = new Concepto
            {
                ClaveProdServ = Constants.CFDI.VER_4_0.TDC.PAGO_CVE_PROD_SERV,
                Cantidad = Constants.ONE,
                ClaveUnidad = Constants.CFDI.VER_4_0.TDC.PAGO_CVE_UNIDAD,
                Descripcion = Constants.CFDI.VER_4_0.TDC.PAGO_DESCRIPCION,
                ValorUnitario = Constants.ZERO,
                Importe = Constants.ZERO,
                ObjetoImp = Constants.CFDI.VER_4_0.OBJETO_IMP_NO,
            };

            comprobantePago.Conceptos.Concepto = new[] { concepto };
            var Complemento_Pagos = new CFDI.Models.Complementos.v2_0.Pagos();

            var lista_pagos = new List<CFDI.Models.Complementos.v2_0.Pagos_Pago>();
            var _todos_los_pagos = new List<PagoModel>();

            var importe = new Importe();
            importe.Importes = new List<Importe>();

            foreach (var comprobante in comprobantes)
            {
                var ultimoPago = (await data.Query<ent.ComprobantePago>()
                    .Where(e => e.UUID_Comprobante == comprobante.UUID && e.Estatus == ComprobantePagoEstatus.Pagado)
                    .OrderByDescending(e => e.Parcialidad)
                    .Select(e => new ent.ComprobantePago
                    {
                        Parcialidad = e.Parcialidad,
                        SaldoNuevo = e.SaldoNuevo,
                        SaldoAnterior = e.SaldoAnterior
                    })
                    .FirstOrDefaultAsync()) ?? new Func<ent.ComprobantePago>(() =>
                    {
                        var compPago = new ent.ComprobantePago();
                        compPago.SaldoAnterior = comprobante.Total;
                        compPago.SaldoNuevo = comprobante.Total;
                        return compPago;
                    })();

                var _distribucionesComprobante = distribuciones.Where(e => new Guid(e.Uuid) == comprobante.UUID).ToList();
            
                comprobante.RecoverCFDI();

                ComprobanteAbstract cfdi = comprobante.ComprobanteCfdi;

                var impuestos = await data.Query<ent.ComprobanteImpuesto>().Where(e => e.UUID == comprobante.UUID).ToArrayAsync();
                comprobantePago.ComprobanteImpuestos = new List<ent.ComprobanteImpuesto>(impuestos);

                var impuesto_global =
                    impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).Sum(e => e.TasaOCuota)
                    - impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).Sum(e => e.TasaOCuota);

                foreach (var distrib in _distribucionesComprobante)
                {
                    distrib.Cantidad = distrib.Pago.Cantidad * distrib.Porcentaje;
                    distrib.CantidadAntesImpuestos = distrib.Cantidad / (1M + impuesto_global);
                    distrib.Impuestos = new List<ImpuestoModel>();
                    foreach (var impuesto in impuestos)
                    {
                        var _imp = new ImpuestoModel
                        {
                            Base = distrib.CantidadAntesImpuestos,
                            Impuesto = impuesto.Impuesto,
                            TasaOCuota = impuesto.TasaOCuota,
                            TipoImpuesto = impuesto.TipoImpuesto
                        };
                        _imp.CalcularParaComprobante();
                        distrib.Impuestos.Add(_imp);
                    }
                }

                foreach (var referencia in _distribucionesComprobante.GroupBy(e => new { e.FormaDePago, e.Referencia }))
                {
                    var fechaPago = referencia.First().FechaPago;
                    ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fechaPago.Date);
                    var cantidad = referencia.Sum(e => e.Cantidad);
                    var pago = new CFDI.Models.Complementos.v2_0.Pagos_Pago()
                    {
                        FechaPago = fechaPago.ToString(Constants.CFDI.Formato.Fecha),
                        FormaDePagoP = referencia.Key.FormaDePago,
                        MonedaP = Constants.MONEDA_NACIONAL,
                        TipoCambioP = Constants.ONE,
                        Monto = cantidad.ToImporteMXN(),
                        NumOperacion = referencia.Key.Referencia,
                        ImpuestosP = new CFDI.Models.Complementos.v2_0.Pagos_ImpuestosP()
                    };

                    var _los_pagos_referencias = new List<PagoModel>();

                    var lista_doctos = new List<CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado>();
                    foreach (var distribucion in referencia)
                    {
                        var _el_pago = new PagoModel()
                        {
                            UUID = new Guid(distribucion.Uuid),
                            Importe = distribucion.CantidadAntesImpuestos,
                            ImportePagado = distribucion.Cantidad,
                            Parcialidad = ++ultimoPago.Parcialidad,
                            SaldoAnterior = ultimoPago.SaldoNuevo,
                            FechaPago = fechaInfo,
                            Referencia = $"{referencia.Key.FormaDePago}:{referencia.Key.Referencia}",
                            SaldoNuevo = ultimoPago.SaldoNuevo - distribucion.Cantidad,
                        };
                        ultimoPago.SaldoAnterior = ultimoPago.SaldoNuevo;
                        ultimoPago.SaldoNuevo -= distribucion.Cantidad;
                        var diff = comprobante.Total.ToImporte().ToDecimal() - (ultimoPago.SaldoNuevo.ToImporte().ToDecimal() + distribucion.Cantidad.ToImporte().ToDecimal());
                        if (Math.Abs(diff) == 0.01M)
                        {
                            _el_pago.SaldoNuevo = ultimoPago.SaldoNuevo += diff;
                        }

                        var doctoRel = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado()
                        {
                            IdDocumento = distribucion.Uuid,
                            Folio = comprobante.Folio,
                            Serie = comprobante.Serie,
                            MonedaDR = Constants.MONEDA_NACIONAL,
                            NumParcialidad = _el_pago.Parcialidad.ToString(),
                            ImpSaldoAnt = _el_pago.SaldoAnterior.ToImporteMXN(),
                            ImpPagado = _el_pago.ImportePagado.ToImporteMXN(),
                            EquivalenciaDR = Constants.ONE,
                            ImpSaldoInsoluto = _el_pago.SaldoNuevo.ToImporteMXN(),
                            ObjetoImpDR = Constants.CFDI.VER_4_0.OBJETO_IMP_SI,
                            ImpuestosDR = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR()
                        };

                        doctoRel.ImpSaldoInsoluto =
                            (doctoRel.ImpSaldoAnt.ToDecimal() - doctoRel.ImpPagado.ToDecimal()).ToImporteMXN();

                        var retenciones = new List<CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR_RetencionDR>();
                        var traslados = new List<CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR_TrasladoDR>();
                        foreach (var impuesto in distribucion.Impuestos)
                        {
                            importe.SubTotal += Math.Round(impuesto.Base, 2, MidpointRounding.ToEven);
                            switch (impuesto.TipoImpuesto)
                            {
                                case Constants.TipoImpuesto.RETENCION:

                                    var retencion = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR_RetencionDR
                                    {
                                        BaseDR = impuesto.Base.ToImporte(),
                                        ImpuestoDR = impuesto.Impuesto,
                                        TipoFactorDR = "Tasa",
                                        TasaOCuotaDR = impuesto.TasaOCuota.ToCantidad(),
                                        ImporteDR = impuesto.Importe.ToImporte()
                                    };
                                    retenciones.Add(retencion);
                                    importe.Retencion += Math.Round(impuesto.Base * impuesto.TasaOCuota, 2, MidpointRounding.ToEven);
                                    break;
                                case Constants.TipoImpuesto.TRASLADO:
                                    var traslado = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR_TrasladoDR()
                                    {
                                        BaseDR = impuesto.Base.ToImporte(),
                                        ImpuestoDR = impuesto.Impuesto,
                                        TipoFactorDR = "Tasa",
                                        TasaOCuotaDR = impuesto.TasaOCuota.ToCantidad(),
                                        ImporteDR = impuesto.Importe.ToImporte()
                                    };
                                    traslados.Add(traslado);
                                    importe.Traslado += Math.Round(impuesto.Base * impuesto.TasaOCuota, 2, MidpointRounding.ToEven);
                                    break;
                            }
                            _el_pago.Impuestos.Add(impuesto);
                        }
                        if (retenciones.Any())
                        {
                            doctoRel.ImpuestosDR.RetencionesDR = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_RetencionesDR
                            {
                                RetencionDR = retenciones.ToArray()
                            };
                        }
                        if (traslados.Any())
                        {
                            doctoRel.ImpuestosDR.TrasladosDR = new CFDI.Models.Complementos.v2_0.Pagos_DoctoRelacionado_ImpuestosDR_TrasladosDR
                            {
                                TrasladoDR = traslados.ToArray()
                            };
                        }
                        lista_doctos.Add(doctoRel);
                        _los_pagos_referencias.Add(_el_pago);
                    }

                    var qRet = _los_pagos_referencias.SelectMany(e => e.Impuestos).Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).GroupBy(e => e.Impuesto);
                    if (qRet.Any())
                    {
                        pago.ImpuestosP.RetencionesP = pago.ImpuestosP.RetencionesP ?? new CFDI.Models.Complementos.v2_0.Pagos_ImpuestosP_RetencionesP();
                        pago.ImpuestosP.RetencionesP.RetencionP = qRet.Select(e =>
                        {
                            return new CFDI.Models.Complementos.v2_0.Pagos_ImpuestosP_RetencionesP_RetencionP
                            {
                                ImporteP = e.Sum(e => e.Importe).ToImporte(),
                                ImpuestoP = e.Key
                            };
                        }).ToArray();
                    }

                    var qTra = _los_pagos_referencias.SelectMany(e => e.Impuestos).Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).GroupBy(e => new { e.Impuesto, e.TasaOCuota });
                    if (qTra.Any())
                    {
                        pago.ImpuestosP.TrasladosP = pago.ImpuestosP.TrasladosP ?? new CFDI.Models.Complementos.v2_0.Pagos_ImpuestosP_TrasladosP();
                        pago.ImpuestosP.TrasladosP.TrasladoP = qTra.Select(e =>
                        {
                            return new CFDI.Models.Complementos.v2_0.Pagos_ImpuestosP_TrasladosP_TrasladoP
                            {
                                BaseP = e.Sum(e => e.Base).ToImporte(),
                                ImpuestoP = e.Key.Impuesto,
                                TipoFactorP = "Tasa",
                                TasaOCuotaP = e.Key.TasaOCuota.ToCantidad(),
                                ImporteP = e.Sum(e => e.Importe).ToImporte(),
                            };
                        }).ToArray();
                    }

                    pago.DoctoRelacionado = lista_doctos.ToArray();
                    lista_pagos.Add(pago);
                    _todos_los_pagos.AddRange(_los_pagos_referencias);
                }
            }

            var gRet = _todos_los_pagos.SelectMany(e => e.Impuestos).Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION);
            var gTra = _todos_los_pagos.SelectMany(e => e.Impuestos).Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO);
            var totales = new CFDI.Models.Complementos.v2_0.Pagos_Totales();

            var qgRet002 = gRet.Where(e => e.Impuesto == "002");
            var qgRet001 = gRet.Where(e => e.Impuesto == "001");
            var qgRet003 = gRet.Where(e => e.Impuesto == "003");
            var qgTra002_0 = gTra.Where(e => e.Impuesto == "002" && e.TasaOCuota == 0M);
            var qgTra002_16 = gTra.Where(e => e.Impuesto == "002" && e.TasaOCuota == 0.16M);
            var qgTra002_8 = gTra.Where(e => e.Impuesto == "002" && e.TasaOCuota == 0.08M);

            Complemento_Pagos.Pago = lista_pagos.ToArray();

            if (qgRet002.Any())
            {
                Func<Pagos_DoctoRelacionado, bool> tieneRetenciones = e => e.ImpuestosDR.RetencionesDR != null;
                Func<Pagos_DoctoRelacionado, decimal> generaSumaDoctos = f => f.ImpuestosDR.RetencionesDR.RetencionDR.Sum(g => g.ImporteDR.ToDecimal());
                Func<Pagos_Pago, decimal> generaSuma = e => e.DoctoRelacionado.Where(tieneRetenciones).Sum(generaSumaDoctos);

                var totalIvaRet = Complemento_Pagos.Pago.Sum(generaSuma);
                totales.TotalRetencionesIVA = totalIvaRet.ToImporteMXN();
            }
            if (qgRet001.Any()) { totales.TotalRetencionesISR = qgRet001.Sum(e => e.Importe).ToImporteMXN(); }
            if (qgRet003.Any()) { totales.TotalRetencionesIEPS = qgRet003.Sum(e => e.Importe).ToImporteMXN(); }

            if (qgTra002_0.Any() && qgTra002_0.Sum(e => e.Base) > 0) { totales.TotalTrasladosBaseIVA0 = qgTra002_0.Sum(e => e.Base).ToImporteMXN(); }
            if (qgTra002_16.Any() && qgTra002_16.Sum(e => e.Base) > 0) { totales.TotalTrasladosBaseIVA16 = qgTra002_16.Sum(e => e.Base).ToImporteMXN(); }
            if (qgTra002_8.Any() && qgTra002_8.Sum(e => e.Base) > 0) { totales.TotalTrasladosBaseIVA8 = qgTra002_8.Sum(e => e.Base).ToImporteMXN(); }
            if (qgTra002_0.Any() && qgTra002_0.Sum(e => e.Importe) > 0) { totales.TotalTrasladosImpuestoIVA0 = qgTra002_0.Sum(e => e.Importe).ToImporteMXN(); }
            if (qgTra002_16.Any() && qgTra002_16.Sum(e => e.Importe) > 0)
            {
                var totalIvaTra = Complemento_Pagos.Pago.Sum(e => e.DoctoRelacionado.Sum(f => f.ImpuestosDR.TrasladosDR.TrasladoDR.Sum(g => g.ImporteDR.ToDecimal())));
                totales.TotalTrasladosImpuestoIVA16 = totalIvaTra.ToImporteMXN();
            }
            if (qgTra002_8.Any() && qgTra002_8.Sum(e => e.Importe) > 0) { totales.TotalTrasladosImpuestoIVA8 = qgTra002_8.Sum(e => e.Importe).ToImporteMXN(); }
            totales.MontoTotalPagos = Complemento_Pagos.Pago.Sum(e => e.Monto.ToDecimal()).ToImporteMXN();

            Complemento_Pagos.Totales = totales;

            corregirTotales(Complemento_Pagos);

            comprobantePago.Complemento.Instancia<Complemento_Normal>().Pagos = Complemento_Pagos;

            yield return (comprobantePago, fecha, fechaRegistro, _todos_los_pagos, folio);
        }

        private void corregirTotales(Pagos pagos)
        {
            decimal subtotal = 0M, total = 0M, retenciones = 0M, traslados = 0M;
            bool tieneRetenciones = true;

            foreach (var pago in pagos.Pago)
            {
                var trasladosP = pago.ImpuestosP.TrasladosP ?? new Pagos_ImpuestosP_TrasladosP { TrasladoP = new Pagos_ImpuestosP_TrasladosP_TrasladoP[0] };
                var retencionesP = pago.ImpuestosP.RetencionesP ?? new Pagos_ImpuestosP_RetencionesP { RetencionP = new Pagos_ImpuestosP_RetencionesP_RetencionP[0] };
                tieneRetenciones = pago.ImpuestosP.RetencionesP != null;
                subtotal += trasladosP.TrasladoP.Sum(e => e.BaseP.ToDecimal());
                traslados += trasladosP.TrasladoP.Sum(e => e.ImporteP.ToDecimal());
                retenciones += retencionesP.RetencionP.Sum(e => e.ImporteP.ToDecimal());
                total += pago.Monto.ToDecimal();
            }
            pagos.Totales.TotalTrasladosBaseIVA16 = subtotal.ToImporteMXN();
            if (tieneRetenciones) pagos.Totales.TotalRetencionesIVA = retenciones.ToImporteMXN();
            pagos.Totales.TotalTrasladosImpuestoIVA16 = traslados.ToImporteMXN();
            pagos.Totales.MontoTotalPagos = total.ToImporteMXN();
        }
    }

    class Importe
    {
        public List<Importe> Importes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Traslado { get; set; }
        public decimal Retencion { get; set; }
        public decimal Total { get; set; }
    }
}
