using SCT.CFDI.Models.Complementos.v1_2;
using SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ent = SCT.Common.Entities;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0Liquidacion : ProcesadorComprobanteCuotaBase
    {
        public ProcesadorComprobante4_0Liquidacion(ISCTData data)
        {
            TipoDocumento = TipoDocumento.Liquidacion;
            Cardinalidad = Common.Models.Cardinalidad.Uno;
            this.data = data;
        }

        public async override IAsyncEnumerable<(ComprobanteAbstract, DateTime, ent.DimensionFecha, ent.FolioDetalle)> Generar(GenerarComprobanteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            if (string.IsNullOrWhiteSpace(contable.SerieLiquidacion))
            {
                throw new Exception("No se ha configurado el valor de la serie para los comprobantes de liquidación.");
            }

            DateTime fecha = DateTime.Now;
            ent.DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
            ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("liq_4_0")).Data.RootElement.GetRawText());

            var socio = data.Query<ent.Socio>().Where(e => e.SocioId == model.Liquidacion.SocioId).Select(e =>
            new
            {
                e.RegimenFiscal,
                e.Curp,
                e.SocioId
            }).First();

            ent.FolioDetalle folio = await data.ObtenerSiguienteFolioAsync(contable.SerieLiquidacion, token, "Serie para las liquidaciones de socio");

            Comprobante comprobante = new Comprobante()
            {
                Serie = folio.Serie,
                Folio = folio.Folio.ToString(),
                Fecha = fecha.ToString(Constants.CFDI.Formato.Fecha),
                Moneda = model.DatosComprobante.Moneda,
                TipoDeComprobante = Constants.CFDI.VER_4_0.TDC.NOMINA,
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
                    RegimenFiscalReceptor = "605",
                    UsoCFDI = model.DatosComprobante.UsoCFDI
                },
                Conceptos = new Conceptos()
            };

            comprobante.Complemento = new Complemento_Normal();
            comprobante.Complemento.Nomina = new Nomina
            {
                FechaPago = fecha.ToString(Constants.CFDI.Formato.FechaNomina),
                FechaInicialPago = fecha.ToString(Constants.CFDI.Formato.FechaNomina),
                FechaFinalPago = fecha.ToString(Constants.CFDI.Formato.FechaNomina),
                NumDiasPagados = 1.ToString()
            };
            comprobante.Complemento.Nomina.Receptor = new Nomina_Receptor
            {
                Curp = socio.Curp,
                TipoContrato = configuracion.Liquidacion_TipoContrato,
                TipoRegimen = configuracion.Liquidacion_TipoRegimen,
                NumEmpleado = "ACT" + $"000000{socio.SocioId}".PadRight(6),
                PeriodicidadPago = configuracion.Liquidacion_PeriodicidadPago,
                ClaveEntFed = "SIN"
            };

            var percepciones = new List<Nomina_Percepciones_Percepcion>();
            {
                if (model.Liquidacion.Comprobantes.Sum(e => e.SubTotal) > 0)
                {
                    percepciones.Add(new Nomina_Percepciones_Percepcion
                    {
                        Clave = "001",
                        TipoPercepcion = "023",
                        Concepto = "Servicios de autotransporte",
                        ImporteExento = 0M.ToImporteMXN(),
                        ImporteGravado = model.Liquidacion.Comprobantes.Sum(e => e.SubTotal).ToImporteMXN(),
                    });
                }

                if (model.Liquidacion.Comprobantes.Sum(e => e.ImpuestosTrasladados) > 0)
                {
                    percepciones.Add(new Nomina_Percepciones_Percepcion
                    {
                        Clave = "002",
                        TipoPercepcion = "023",
                        Concepto = "Iva Trasladado",
                        ImporteExento = 0M.ToImporteMXN(),
                        ImporteGravado = model.Liquidacion.Comprobantes.Sum(e => e.ImpuestosTrasladados).ToImporteMXN(),
                    });
                }

            };
            var deducciones = new List<Nomina_Deducciones_Deduccion>();
            {
                if (model.Liquidacion.Comprobantes.Sum(e => e.Deducciones.Sum(f => f.Importe)) > 0)
                {
                    deducciones.Add(new Nomina_Deducciones_Deduccion
                    {
                        Clave = "003",
                        TipoDeduccion = "004",
                        Concepto = "Deducciones administrativas",
                        Importe = model.Liquidacion.Comprobantes.Sum(e => e.Deducciones.Sum(f => f.Importe)).ToImporteMXN(),
                    });
                }

                if (model.Liquidacion.Comprobantes.Sum(e => e.ImpuestosRetenidos) > 0)
                {
                    deducciones.Add(new Nomina_Deducciones_Deduccion
                    {
                        Clave = "004",
                        TipoDeduccion = "002",
                        Concepto = "Iva Retenido",
                        Importe = model.Liquidacion.Comprobantes.Sum(e => e.ImpuestosRetenidos).ToImporteMXN(),
                    });
                }

            };

            var importeExcento = percepciones.Sum(e => e.ImporteExento.ToDecimal());
            var importeGravado = percepciones.Sum(e => e.ImporteGravado.ToDecimal());
            var deduccionesOtr = deducciones.Where(e => e.TipoDeduccion != "002").Sum(e => e.Importe.ToDecimal());
            var deduccionesRet = deducciones.Where(e => e.TipoDeduccion == "002").Sum(e => e.Importe.ToDecimal());

            if ((importeExcento + importeGravado) > 0)
            {
                comprobante.Complemento.Nomina.TotalPercepciones = (importeExcento + importeGravado).ToImporteMXN();
            }

            if ((deduccionesOtr + deduccionesRet) > 0)
            {
                comprobante.Complemento.Nomina.TotalDeducciones = (deduccionesOtr + deduccionesRet).ToImporteMXN();
            }

            comprobante.Complemento.Nomina.Percepciones = new Nomina_Percepciones();
            comprobante.Complemento.Nomina.Percepciones.Percepcion = percepciones.ToArray();

            //comprobante.Complemento.Nomina.Percepciones.TotalSueldos = 0M.ToImporteMXN();
            if ((importeExcento + importeGravado) > 0)
            {
                comprobante.Complemento.Nomina.Percepciones.TotalSeparacionIndemnizacion = (importeExcento + importeGravado).ToImporteMXN();
            }

            comprobante.Complemento.Nomina.Percepciones.TotalGravado = importeGravado.ToImporteMXN();
            comprobante.Complemento.Nomina.Percepciones.TotalExento = importeExcento.ToImporteMXN(); ;

            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion = new Nomina_Percepciones_SeparacionIndemnizacion();
            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion.TotalPagado = (importeExcento + importeGravado).ToImporteMXN();
            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion.NumAñosServicio = "0";
            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion.UltimoSueldoMensOrd = 0M.ToImporteMXN();
            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion.IngresoAcumulable = (importeExcento + importeGravado).ToImporteMXN();
            comprobante.Complemento.Nomina.Percepciones.SeparacionIndemnizacion.IngresoNoAcumulable = 0M.ToImporteMXN();

            comprobante.Complemento.Nomina.Deducciones = new Nomina_Deducciones();
            comprobante.Complemento.Nomina.Deducciones.Deduccion = deducciones.ToArray();

            if (deduccionesRet > 0)
            {
                comprobante.Complemento.Nomina.Deducciones.TotalImpuestosRetenidos = deduccionesRet.ToImporteMXN();
            }
            if (deduccionesOtr > 0)
            {
                comprobante.Complemento.Nomina.Deducciones.TotalOtrasDeducciones = deduccionesOtr.ToImporteMXN();
            }

            comprobante.SubTotal = (importeGravado + importeExcento).ToImporteMXN();
            if ((deduccionesOtr + deduccionesRet) > 0)
            {
                comprobante.Descuento = (deduccionesOtr + deduccionesRet).ToImporteMXN();
            }
            comprobante.Total = ((importeGravado + importeExcento) - (deduccionesOtr + deduccionesRet)).ToImporteMXN();

            List<Concepto> conceptos = new List<Concepto>();
            Concepto concepto = new Concepto
            {
                ClaveProdServ = configuracion.ClaveProdServ,
                Cantidad = "1",
                ClaveUnidad = configuracion.ClaveUnidad,
                Descripcion = "Pago de nómina",
                ValorUnitario = comprobante.SubTotal,
                Importe = comprobante.SubTotal,
                Descuento = comprobante.Descuento,
                ObjetoImp = Constants.CFDI.VER_4_0.OBJETO_IMP_NO
            };
            conceptos.Add(concepto);

            comprobante.Conceptos = new Conceptos();
            comprobante.Conceptos.Concepto = conceptos.ToArray();

            comprobante.Sello = string.Empty;
            comprobante.Certificado = string.Empty;
            comprobante.NoCertificado = string.Empty;

            yield return (comprobante, fecha, fechaInfo, folio);
        }
    }
}
