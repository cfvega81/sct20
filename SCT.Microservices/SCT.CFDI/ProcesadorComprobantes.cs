using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using v33 = SCT.CFDI.Models.v3_3;
using v40 = SCT.CFDI.Models.v4_0;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Settings;
using SolucionFactible;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using ent = SCT.Common.Entities;

namespace SCT.CFDI;

public class ProcesadorComprobantes : IDisposable
{
    #region Variables
    private readonly ILogger<ProcesadorComprobantes> logger;
    private readonly ISettingLogic settingLogic;
    private ISCTData data;
    private readonly AppSettings appSettings;
    private readonly AppSecureSettings secure;
    private ContableModel contable;
    private GeneralesModel generales;
    private KeyPassFEModel fe;
    #endregion

    #region Constructor y metodos relacionados
    public ProcesadorComprobantes(ILogger<ProcesadorComprobantes> logger, ISettingLogic settingLogic, AppSettings appSettings, AppSecureSettings secure)
    {
        this.logger = logger;
        this.settingLogic = settingLogic;
        this.appSettings = appSettings;
        this.secure = secure;
    }

    public void Init(ISCTData data)
    {
        this.data = data;
    }

    public async Task Init()
    {
        contable = await settingLogic.ObtenerContable();
        generales = await settingLogic.ObtenerGenerales();
        fe = await settingLogic.ObtenerKeyPassFE();
    }

    public void Dispose()
    {
    }
    #endregion

    #region Acciones
    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Procesar(GenerarComprobanteModel model, string token, string basePath)
    {
        logger.LogInformation("Inicia el proceso de generación de comprobantes");
        IProcesadorComprobante procesador = ObtenerProcesador(model.Tipo, model.Cardinalidad, model.TipoViaje, model.Modo, contable.VersionComprobante);
        ISelladorComprobante sellador = ObtenerSellador(contable.VersionComprobante);
        IPAC pac = ObtenerPAC(fe, contable, appSettings);
        Dictionary<string, string> dicNamespaces = ObtenerNamespaces(contable.VersionComprobante);
        IPagadorComprobante pagador = ObtenerPagador(contable.VersionComprobante);
        await foreach (var (comprobante, fecha, fechaInfo, folio) in procesador.Generar(model, contable, generales, token))
        {
            if (model.DatosComprobante.MetodoPago == Constants.CFDI.MDP_PagoUnaExhibicion(contable.VersionComprobante))
            {
                model.Pagos = new List<PagoModel>
                    {
                        new PagoModel
                        {
                            FechaPago = fechaInfo,
                            Referencia = model.DatosComprobante.Cuenta
                        }
                    };
            }

            sellador.Sellar(comprobante, fe, appSettings, secure, basePath);
            await foreach (var timbrado in pac.Timbrar(comprobante, dicNamespaces))
            {
                comprobante.Timbrado = timbrado;
            }
            await pagador.Pagar(comprobante, model.Pagos, fecha, fechaInfo, token);
            yield return (comprobante, fecha, fechaInfo, folio);
        }
        logger.LogInformation("Termina el proceso de generación de comprobantes");
    }

    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> ProcesarCartaPorte(GenerarCartaPorteModel model, string token, string basePath)
    {
        logger.LogInformation("Inicia el proceso de generación de comprobantes de ingreso con carta porte.");
        IProcesadorComprobanteCartaPorte procesador = ObtenerProcesadorCartaPorte(contable.VersionComprobante, contable.VersionCartaPorte, model.TipoGeneracion, model.Cardinalidad);
        ISelladorComprobante sellador = ObtenerSellador(contable.VersionComprobante);
        IPAC pac = ObtenerPAC(fe, contable, appSettings);
        Dictionary<string, string> dicNamespaces = ObtenerNamespaces(contable.VersionComprobante);
        IPagadorComprobante pagador = ObtenerPagador(contable.VersionComprobante);
        await foreach (var (comprobante, fecha, fechaInfo, folio) in procesador.Generar(model, contable, generales, token))
        {
            if (fecha == DateTime.MinValue) continue;
            sellador.Sellar(comprobante, fe, appSettings, secure, basePath);
            await foreach (var timbrado in pac.Timbrar(comprobante, dicNamespaces))
            {
                comprobante.Timbrado = timbrado;
            }
            await pagador.Pagar(comprobante, new List<PagoModel>(), fecha, fechaInfo, token);
            yield return (comprobante, fecha, fechaInfo, folio);
        }
        logger.LogInformation("Termina el proceso de generación de comprobantes de ingreso con carta porte.");
    }

    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> ProcesarNotaCredito(GenerarNotaCreditoModel model, string token, string basePath)
    {
        logger.LogInformation("Inicia el proceso de generación de nota de crédito.");
        IProcesadorNotaCredito procesador = ObtenerProcesadorNotaCredito(contable.VersionComprobante);
        ISelladorComprobante sellador = ObtenerSellador(contable.VersionComprobante);
        IPAC pac = ObtenerPAC(fe, contable, appSettings);
        Dictionary<string, string> dicNamespaces = ObtenerNamespaces(contable.VersionComprobante);
        await foreach (var (comprobante, fecha, fechaInfo, folio) in procesador.Generar(model, contable, generales, token))
        {
            sellador.Sellar(comprobante, fe, appSettings, secure, basePath);
            await foreach (var timbrado in pac.Timbrar(comprobante, dicNamespaces))
            {
                comprobante.Timbrado = timbrado;
            }
            yield return (comprobante, fecha, fechaInfo, folio);
        }
        logger.LogInformation("Termina el proceso de generación de nota de crédito.");
    }

    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Pagar(PagarComprobanteModel model, string token, string basePath)
    {
        logger.LogInformation("Inicia el proceso de pago de comprobantes");

        var uuids = model.Distribuciones.Select(x => new Guid(x.Uuid)).Distinct().ToList();
        var fechas = model.Distribuciones.Select(e => e.FechaPago.Date).Distinct().ToList();

        //Consultas
        // - Obtener los comprobantes registrados para conocer su fecha de registro
        var comprobantesRegistrados =
            await data.Query<ent.Comprobante>()
            .Where(e => uuids.Contains(e.UUID))
            .Select(e => new { e.UUID, e.Serie, e.Folio, e.FechaRegistroId })
            .ToDictionaryAsync(e => e.UUID, e => e);

        // - Obtener los pagos de los comprobantes registrados para conocer su fecha de ultimo pago
        var pagosRegistrados =
            (await data.Query<ent.ComprobantePago>()
            .Where(e => uuids.Contains(e.UUID_Comprobante) && e.Estatus == ComprobantePagoEstatus.Pagado)
            .OrderByDescending(e => e.FechaPagoId)
            .Select(e => new { e.UUID_Comprobante, e.FechaPagoId })
            .ToListAsync())
            .GroupBy(e => e.UUID_Comprobante)
            .ToDictionary(e => e.Key, e => e.FirstOrDefault());

        // - Obtener las fechas de las distribuciones registradas
        var dicFechas =
            await data.Query<ent.DimensionFecha>()
            .Where(e => fechas.Contains(e.Fecha))
            .Select(e => new { e.DimensionFechaId, e.Fecha })
            .ToDictionaryAsync(e => e.Fecha, e => e.DimensionFechaId);

        //Validaciones
        // - Que ninguna fecha de pago sea menor a la fecha de registro de comprobante
        foreach (var distribucion in model.Distribuciones)
        {
            var fechaPago = dicFechas[distribucion.FechaPago.Date];
            distribucion.Pago = model.Pagos.Where(e => e.Referencia == distribucion.Referencia).FirstOrDefault();
            var _comprobante = comprobantesRegistrados[new Guid(distribucion.Uuid)];
            if (_comprobante.FechaRegistroId > fechaPago)
            {
                throw new Exception($"La fecha de pago debe ser igual o mayor a la fecha del comprobante, comprobante {_comprobante.Folio}-{_comprobante.Serie}, pago con referencia {distribucion.Referencia}");
            }
        }

        // - Que la fecha del pago de la distribucion sea mayor que la fecha del ultimo pago
        foreach (var distribucion in model.Distribuciones.GroupBy(e => new Guid(e.Uuid)).Select(e => e.OrderBy(e => e.FechaPago.Date).FirstOrDefault()))
        {
            var fechaPago = dicFechas[distribucion.FechaPago.Date];
            var _comprobante = comprobantesRegistrados[new Guid(distribucion.Uuid)];
            if (pagosRegistrados.ContainsKey(new Guid(distribucion.Uuid)))
            {
                var _pago = pagosRegistrados[new Guid(distribucion.Uuid)];
                if (_pago.FechaPagoId > fechaPago)
                {
                    throw new Exception($"La fecha de pago debe ser igual o mayor a la ultima fecha de pago recibida por el comprobante, comprobante {_comprobante.Folio}-{_comprobante.Serie}, pago con referencia {distribucion.Referencia}");
                }
            }
        }

        //Obtener todos los comprobantes
        var comprobantes = await data.Query<ent.Comprobante>().Where(e => uuids.Contains(e.UUID)).ToArrayAsync();

        //Obtener todas las notas de credito
        var qNotasCredito = from nc in data.Query<ent.NotaCredito>()
                            join cnc in data.Query<ent.ComprobanteNotaCredito>().Where(e => e.Estatus == Estatus.Activa)
                            on nc.NotaCreditoId equals cnc.NotaCreditoId
                            where uuids.Contains(cnc.UUID_Comprobante)
                            select nc;

        var notasCredito = await qNotasCredito.ToArrayAsync();

        IPAC pac = ObtenerPAC(fe, contable, appSettings);
        IProcesadorComprobantePago procesador = ObtenerProcesadorComprobantePago(Constants.CFDI.VER_4_0.VER);
        ISelladorComprobante sellador = ObtenerSellador(Constants.CFDI.VER_4_0.VER);
        IPagadorComprobante pagador = ObtenerPagador(Constants.CFDI.VER_4_0.VER);
        Dictionary<string, string> dicNamespaces = ObtenerNamespaces(Constants.CFDI.VER_4_0.VER);

        await foreach (var (cfdi, fecha, fechaInfo, pagos, folio) in procesador.Pagar(comprobantes, model.Distribuciones, contable, generales, token))
        {
            sellador.Sellar(cfdi, fe, appSettings, secure, basePath);
            await foreach (var timbrado in pac.Timbrar(cfdi, dicNamespaces))
            {
                cfdi.Timbrado = timbrado;
            }
            await pagador.Pagar(cfdi, pagos, fecha, fechaInfo, token);
            cfdi.MetodoPago = cfdi.MetodoPago ?? String.Empty;
            cfdi.FormaPago = cfdi.FormaPago ?? String.Empty;
            yield return (cfdi, fecha, fechaInfo, folio);
        }

        logger.LogInformation("Termina el proceso de pago de comprobantes");
    }

    public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha)> Cancelar(CancelarComprobanteModel model, string token, string tokenAuth, string basePath)
    {
        logger.LogInformation("Inicia el proceso de cancelación de comprobantes");

        var uuidsCancelar = model.Detalle.Select(e => e.Uuid);

        //Obtener todos los comprobantes
        var comprobantes = await data.Query<ent.Comprobante>().Where(e => uuidsCancelar.Contains(e.UUID)).ToArrayAsync();

        //Agrupar por versiones de CFDI
        var versiones = comprobantes.GroupBy(e => e.Version);

        IPAC pac = ObtenerPAC(fe, contable, appSettings);

        var canceladores = versiones.Select(e => new { e.Key, cancelador = ObtenerCancelador(e.Key) }).ToDictionary(e => e.Key, e => e.cancelador);

        foreach (var det in model.Detalle)
        {
            var comp = comprobantes.Where(e => e.UUID == det.Uuid).First();
            var cancelador = canceladores[comp.Version];
            await foreach (var (comprobante, fecha, fechaInfo) in cancelador.Cancelar(model, token))
            {
                comprobante.Cancelacion = await pac.Cancelar(det.Uuid, model.RfcEmisor, model.MotivoCancelacion);
                await RegistrarMonitorCancelacion(comprobante.Cancelacion, det, fecha, fechaInfo);
                yield return (comprobante, fecha, fechaInfo);
            }
        }

        logger.LogInformation("Termina el proceso de cancelación de comprobantes");
    }

    public async IAsyncEnumerable<(ResultadoCancelacion, ComprobanteAbstract, DateTime, DimensionFecha)> ReintentarCancelacion(CancelarComprobanteModel model, string token)
    {
        logger.LogInformation("Iniica el proceso de reintento de cancelación de comprobantes");
        var uuids = model.Detalle.Select(e => e.Uuid).ToList();
        var comprobantes = await data.Query<ent.Comprobante>().Where(e => uuids.Contains(e.UUID)).ToArrayAsync();

        IPAC pac = ObtenerPAC(fe, contable, appSettings);

        foreach (var det in model.Detalle)
        {
            var comp = comprobantes.Where(e => e.UUID == det.Uuid).First();
            DateTime fecha = DateTime.Now;
            DimensionFecha fechaInfo = await data.ObtenerFechaAsync(fecha.Date);
            comp.RecoverCFDI();
            ComprobanteAbstract comA = comp.ComprobanteCfdi;
            comA.Timbrado = new ResultadoTimbrado
            {
                UUID = comp.UUID
            };
            var resc = await pac.Cancelar(det.Uuid, model.RfcEmisor, model.MotivoCancelacion);
            await RegistrarMonitorCancelacion(resc, det, fecha, fechaInfo);
            yield return (resc, comA, fecha, fechaInfo);
        }

    }

    public async IAsyncEnumerable<ResultadoCancelacion> CancelarSinEntidades(CancelarComprobanteModel model, string version, string token, string tokenAuth, string basePath)
    {
        logger.LogInformation("Inicia el proceso de cancelación de comprobantes sin entidades");

        IPAC pac = ObtenerPAC(fe, contable, appSettings);

        var cancelador = ObtenerCancelador(version);

        foreach (var det in model.Detalle)
        {
            var cancelacion = await pac.Cancelar(det.Uuid, model.RfcEmisor, model.MotivoCancelacion);
            await RegistrarMonitorCancelacion(cancelacion, det);
            yield return cancelacion;
        }

        logger.LogInformation("Termina el proceso de cancelación de comprobantes sin entidades");
    }

    public async Task RegistrarMonitorCancelacion(ResultadoCancelacion cancelacion, CancelarComprobanteDetalleModel det, DateTime? fecha = null, DimensionFecha fechaInfo = null)
    {
        fecha = fecha ?? DateTime.Now;
        fechaInfo = fechaInfo ?? (await data.ObtenerFechaAsync(fecha.Value));

        var header = data.Query<MonitorCancelacion>().Where(e => e.Uuid == det.Uuid).FirstOrDefault();
        if (header == null)
        {
            header = new MonitorCancelacion()
            {
                Uuid = det.Uuid,
                Folio = det.Folio,
                RazonSocial = det.RazonSocial,
                Rfc = det.Rfc,
                Estatus = $"{cancelacion.Status}",
                Mensaje = cancelacion.Mensaje,
                FechaRegistroId = fechaInfo.DimensionFechaId,
                HoraRegistro = fecha.Value.TimeOfDay,
            };
            await data.RegisterAsync(header);
        }
        else
        {
            header.Estatus = $"{cancelacion.Status}";
            header.Mensaje = cancelacion.Mensaje;
            header.FechaRegistroId = fechaInfo.DimensionFechaId;
            header.HoraRegistro = fecha.Value.TimeOfDay;

            await data.UpdateAsync(header, e => e.Estatus, e => e.Mensaje, e => e.FechaRegistroId, e => e.HoraRegistro);
        }

        var detail = new MonitorCancelacionDetalle
        {
            Uuid = det.Uuid,
            AcuseSat = cancelacion.AcuseSAT != null ? cancelacion.AcuseSAT.ToBase64() : "Acuse no necesario",
            Estatus = cancelacion.Status.ToString(),
            Mensaje = cancelacion.Mensaje,
            FechaRegistroId = fechaInfo.DimensionFechaId,
            HoraRegistro = fecha.Value.TimeOfDay
        };
        await data.RegisterAsync(detail);
    }

    public async IAsyncEnumerable<(ent.Comprobante, ComprobanteAbstract, DateTime, DimensionFecha)> VerificarCancelacion()
    {
        logger.LogInformation("Inicia el proceso de cancelación de comprobantes");
        ICanceladorComprobante cancelador = ObtenerCancelador(contable.VersionComprobante);
        IPAC pac = ObtenerPAC(fe, contable, appSettings);
        await foreach ((SCT.Common.Entities.Comprobante, ComprobanteAbstract, DateTime, DimensionFecha) item in cancelador.VerificarCancelacion())
        {
            var (comprobanteInfo, comprobante, fecha, fechaInfo) = item;

            if (comprobanteInfo.Version == "3.3")
            {
                logger.LogDebug($"La factura {comprobanteInfo.UUID} se cancelará automaticamente por ser versión 3.3");
                comprobante.Cancelacion = new ResultadoCancelacion
                {
                    Mensaje = "Comprobante cancelado por ser versión 3.3",
                    Status = 200,
                    UUID = comprobanteInfo.UUID,
                };
            }
            else
            {
                logger.LogDebug($"Obteniendo estatus de cancelación de la factura {comprobanteInfo.UUID}");
                var comCon = await (
                    from e in data.Query<ComprobanteCancelado>().Include("FechaCancelacion")
                    where e.UUID == comprobanteInfo.UUID
                    select e
                    ).FirstAsync();
                var com40 = comprobante as v40.Comprobante;
                var result = await pac.GetStatus($"{comprobanteInfo.UUID}");
                switch (result.Estatus)
                {
                    case 200:
                    case 204:
                    case 211:
                    case 213:
                        logger.LogDebug($"Estatus de cancelación para la factura {comprobanteInfo.UUID} es {result.Estatus}");
                        var cod = result.Estatus == 200 ? "201" : $"{result.Estatus}";
                        comprobante.Cancelacion = new ResultadoCancelacion()
                        {
                            AcuseSAT = result.AcuseSat,
                            Mensaje = $"{result.Estatus} - {result.Mensaje}",
                            Status = 200,
                            UUID = comprobanteInfo.UUID
                        };
                        break;
                    case 702:
                        logger.LogDebug($"Recuperando motivo de cancelacion para la factura {comprobanteInfo.UUID}");

                        var motivoCancelacion = comCon.MotivoCancelacion;
                        logger.LogDebug($"Se procede a verificar el estado de la cancelación de la factura {comprobanteInfo.UUID}");
                        ResultadoCancelacion resultadoCancelacion = await pac.Cancelar(comprobanteInfo.UUID, com40.Emisor.Rfc, motivoCancelacion);
                        logger.LogDebug($"El resultado de la cancelación para {comprobanteInfo.UUID} es {resultadoCancelacion.Status}");
                        comprobante.Cancelacion = new ResultadoCancelacion
                        {
                            AcuseSAT = resultadoCancelacion.AcuseSAT,
                            Mensaje = $"{resultadoCancelacion.Status} - {resultadoCancelacion.Mensaje}",
                            Status = resultadoCancelacion.Status,
                            UUID = comprobanteInfo.UUID
                        };
                        break;
                    default:
                        comprobante.Cancelacion = new ResultadoCancelacion()
                        {
                            AcuseSAT = result.AcuseSat,
                            Mensaje = $"{result.Estatus} - {result.Mensaje}",
                            Status = result.Estatus,
                            UUID = comprobanteInfo.UUID
                        };
                        logger.LogInformation($"Factura {comprobanteInfo.UUID} => {result.Estatus}: {result.Mensaje}");
                        break;
                }
                await RegistrarMonitorCancelacion(comprobante.Cancelacion, new CancelarComprobanteDetalleModel
                {
                    Folio = $"{comprobante.Folio}-{comprobante.Serie}",
                    RazonSocial = com40.Receptor.Nombre,
                    Rfc = com40.Receptor.Rfc,
                    Uuid = comprobanteInfo.UUID
                });
            }
            yield return (comprobanteInfo, comprobante, fecha, fechaInfo);
        }
        logger.LogInformation("Termina el proceso de cancelación de comprobantes");
    }
    #endregion

    #region Metodos
    private Dictionary<string, string> ObtenerNamespaces(string versionCFDI)
        => versionCFDI switch
        {
            Constants.CFDI.VER_3_3.VER => v33.FENamespace3_3.Instancia.Namespaces,
            Constants.CFDI.VER_4_0.VER => v40.FENamespace4_0.Instancia.Namespaces,
            _ => null
        };
    private IPAC ObtenerPAC(KeyPassFEModel setting, ContableModel contable, AppSettings appSettings)
        => setting.Proveedor switch
        {
            ProveedorEnum.SolucionFactible => new PAC(setting, contable, appSettings, secure),
            _ => null
        };
    private System.Reflection.Assembly getCFDIAssembly(string versionCFDI)
    {
        var path = System.IO.Path.Combine(
            System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetCallingAssembly().Location),
            versionCFDI == Constants.CFDI.VER_3_3.VER ? appSettings.Cfdi.v3_3.Assembly : appSettings.Cfdi.v4_0.Assembly
            );
        return System.Reflection.Assembly.LoadFrom(path);
    }
    private bool isAssignable<T>(Type t)
    {
        return (t.IsAssignableFrom(typeof(T)) || typeof(T).IsAssignableFrom(t)) && t.IsClass && !t.IsAbstract;
    }
    #endregion

    #region Plug-Ins
    private IProcesadorComprobante ObtenerProcesador(TipoDocumento? tipo, Cardinalidad? cardinalidad, TipoFacturacionViaje? tipoFacturacion, ModoFacturacion? modo, string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var procesadores = from t in cfdiAssembly.GetTypes()
                           where isAssignable<IProcesadorComprobante>(t)
                           select (IProcesadorComprobante)Activator.CreateInstance(t, data);
        var procesador = from p in procesadores
                         where p.TipoDocumento == tipo && p.Cardinalidad == cardinalidad && p.TipoFacturacionViaje == tipoFacturacion && p.ModoFacturacion == modo
                         select p;
        return procesador.FirstOrDefault();
    }
    private IProcesadorNotaCredito ObtenerProcesadorNotaCredito(string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var procesadores = from t in cfdiAssembly.GetTypes()
                           where isAssignable<IProcesadorNotaCredito>(t)
                           select (IProcesadorNotaCredito)Activator.CreateInstance(t, data);
        var procesador = from p in procesadores
                         where p.TipoDocumento == TipoDocumento.NotaCredito
                         select p;
        return procesador.FirstOrDefault();
    }
    private IProcesadorComprobanteCartaPorte ObtenerProcesadorCartaPorte(string versionCFDI, string versionCartaPorte, TipoGeneracionCartaPorte tipoGeneracion, TipoCardinalidadCartaPorte cardinalidad)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var procesadores = from t in cfdiAssembly.GetTypes()
                           where isAssignable<IProcesadorComprobanteCartaPorte>(t)
                           select (IProcesadorComprobanteCartaPorte)Activator.CreateInstance(t, data);
        var procesador = from p in procesadores
                         where p.VersionCartaPorte == versionCartaPorte && p.TipoGeneracion == tipoGeneracion && p.Cardinalidad == cardinalidad
                         select p;
        return procesador.FirstOrDefault();
    }
    private ICanceladorComprobante ObtenerCancelador(string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var canceladores = from t in cfdiAssembly.GetTypes()
                           where isAssignable<ICanceladorComprobante>(t)
                           select (ICanceladorComprobante)Activator.CreateInstance(t, data, contable, logger);
        var cancelador = from p in canceladores
                         select p;
        return cancelador.FirstOrDefault();
    }
    private ISelladorComprobante ObtenerSellador(string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var selladores = from t in cfdiAssembly.GetTypes()
                         where isAssignable<SelladorComprobanteBase>(t)
                         select (ISelladorComprobante)Activator.CreateInstance(t);
        var sellador = from p in selladores
                       select p;
        return sellador.FirstOrDefault();
    }
    private IPagadorComprobante ObtenerPagador(string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var pagadores = from t in cfdiAssembly.GetTypes()
                        where isAssignable<IPagadorComprobante>(t)
                        select (IPagadorComprobante)Activator.CreateInstance(t);
        var pagador = from p in pagadores
                      select p;
        return pagador.FirstOrDefault();
    }
    private IProcesadorComprobantePago ObtenerProcesadorComprobantePago(string versionCFDI)
    {
        var cfdiAssembly = getCFDIAssembly(versionCFDI);
        var pagadores = from t in cfdiAssembly.GetTypes()
                        where isAssignable<IProcesadorComprobantePago>(t)
                        select (IProcesadorComprobantePago)Activator.CreateInstance(t, data);
        var pagador = from p in pagadores
                      select p;
        return pagador.FirstOrDefault();
    }
    public void RecoverCFDI(ent.Comprobante comprobante)
    {
        if (comprobante.Version == Constants.CFDI.VER_3_3.VER)
        {
            comprobante.ComprobanteCfdi = comprobante.Cfdi.FromXml<Models.v3_3.Comprobante>();
        }
        else if (comprobante.Version == Constants.CFDI.VER_4_0.VER)
        {
            comprobante.ComprobanteCfdi = comprobante.Cfdi.FromXml<Models.v4_0.Comprobante>();
        }
    }
    #endregion
}
