using SCT.CFDI;
using SCT.CFDI.Models.v3_3;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Linq;
using System.Collections.Generic;
using ent = SCT.Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace SCT.Logic.Comprobantes
{
    public class ProcesadorComprobantePago3_3 : ProcesadorComprobantePagoBase
    {
        public ProcesadorComprobantePago3_3(ISCTData data)
        {
            Version = Constants.CFDI.VER_3_3.VER;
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
                Moneda = Constants.CFDI.VER_3_3.TDC.PAGO_MONEDA,
                Total = Constants.ZERO,
                TipoDeComprobante = Constants.CFDI.VER_3_3.TDC.PAGO,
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
                    UsoCFDI = Constants.CFDI.VER_3_3.TDC.PAGO_USO_CFDI
                },
                Conceptos = new Conceptos(),
                Complemento = new Complemento()
            };

            var concepto = new Concepto
            {
                ClaveProdServ = Constants.CFDI.VER_3_3.TDC.PAGO_CVE_PROD_SERV,
                Cantidad = Constants.ONE,
                ClaveUnidad = Constants.CFDI.VER_3_3.TDC.PAGO_CVE_UNIDAD,
                Descripcion = Constants.CFDI.VER_3_3.TDC.PAGO_DESCRIPCION,
                ValorUnitario = Constants.ZERO,
                Importe = Constants.ZERO,
            };

            comprobantePago.Conceptos.Concepto = new[] { concepto };
            comprobantePago.Complemento.Pagos = new CFDI.Models.Complementos.Pagos();

            var lista_pagos = new List<CFDI.Models.Complementos.Pagos_Pago>();
            var _todos_los_pagos = new List<PagoModel>();


            foreach (var comprobante in comprobantes)
            {
                var ultimoPago = (await data.Query<ent.ComprobantePago>()
                                .Where(e => e.UUID_Comprobante == comprobante.UUID)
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

                Comprobante cfdi = comprobante.ComprobanteCfdi;

                var impuestos = await data.Query<ent.ComprobanteImpuesto>().Where(e => e.UUID == comprobante.UUID).ToArrayAsync();
                comprobantePago.ComprobanteImpuestos = new List<ent.ComprobanteImpuesto>(impuestos);

                var impuesto_global =
                    impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.TRASLADO).Sum(e => e.TasaOCuota)
                    - impuestos.Where(e => e.TipoImpuesto == Constants.TipoImpuesto.RETENCION).Sum(e => e.TasaOCuota);

                foreach (var distrib in _distribucionesComprobante)
                {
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
                    var pago = new CFDI.Models.Complementos.Pagos_Pago()
                    {
                        FechaPago = fechaPago.ToString(Constants.CFDI.Formato.Fecha),
                        FormaDePagoP = referencia.Key.FormaDePago,
                        MonedaP = Constants.MONEDA_NACIONAL,
                        Monto = cantidad.ToImporte(),
                        NumOperacion = referencia.Key.Referencia
                    };

                    var _los_pagos_referencias = new List<PagoModel>();

                    var lista_doctos = new List<CFDI.Models.Complementos.Pagos_DoctoRelacionado>();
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
                        };
                        ultimoPago.SaldoAnterior = ultimoPago.SaldoNuevo;
                        _el_pago.SaldoNuevo = ultimoPago.SaldoNuevo -= distribucion.Cantidad;

                        var doctoRel = new CFDI.Models.Complementos.Pagos_DoctoRelacionado()
                        {
                            IdDocumento = distribucion.Uuid,
                            Folio = comprobante.Folio,
                            Serie = comprobante.Serie,
                            MonedaDR = Constants.MONEDA_NACIONAL,
                            MetodoDePagoDR = Constants.CFDI.VER_3_3.MDP.PPD,
                            NumParcialidad = _el_pago.Parcialidad.ToString(),
                            ImpSaldoAnt = _el_pago.SaldoAnterior.ToImporte(),
                            ImpPagado = _el_pago.ImportePagado.ToImporte(),
                            ImpSaldoInsoluto = _el_pago.SaldoNuevo.ToImporte()
                        };

                        _el_pago.Impuestos.AddRange(distribucion.Impuestos);

                        lista_doctos.Add(doctoRel);
                        _los_pagos_referencias.Add(_el_pago);
                    }

                    pago.DoctoRelacionado = lista_doctos.ToArray();
                    lista_pagos.Add(pago);
                    _todos_los_pagos.AddRange(_los_pagos_referencias);
                }
            }

            comprobantePago.Complemento.Pagos.Pago = lista_pagos.ToArray();

            yield return (comprobantePago, fecha, fechaRegistro, _todos_los_pagos, folio);

        }
    }
}
