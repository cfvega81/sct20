using cancel;
using NLog;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.CFDI;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;
using Timbrado;
using utils = Utilerias;

namespace SolucionFactible;

public class PAC : IPAC, IDisposable
{
    private TimbradoPortTypeClient pac;
    private utils.UtileriasPortTypeClient util;
    private cancel.CancelacionPortTypeClient can;
    private KeyPassFEPACModel pacCfg;
    private AppSettings appSettings;
    private KeyPassFEModel setting;
    private AppSecureSettings secure;
    NLog.Logger logger;

    public PAC(KeyPassFEModel setting, ContableModel contable, AppSettings appSettings, AppSecureSettings secure)
    {
        logger = LogManager.GetCurrentClassLogger();

        this.appSettings = appSettings;
        this.setting = setting;
        this.secure = secure;

        pacCfg = setting.Pacs.Where((KeyPassFEPACModel e) => e.Ambiente == setting.Ambiente && e.Proveedor == setting.Proveedor).First();

        EndpointAddress endPoint = new EndpointAddress(pacCfg.Url);
        pac = new TimbradoPortTypeClient(TimbradoPortTypeClient.EndpointConfiguration.TimbradoHttpsSoap11Endpoint, endPoint);

        EndpointAddress endPointUtil = new EndpointAddress(pacCfg.UrlUtil);
        util = new utils.UtileriasPortTypeClient(utils.UtileriasPortTypeClient.EndpointConfiguration.UtileriasHttpsSoap11Endpoint, endPointUtil);

        if (!string.IsNullOrWhiteSpace(pacCfg.UrlCancel))
        {
            EndpointAddress endPointCancel = new EndpointAddress(pacCfg.UrlCancel);
            can = new CancelacionPortTypeClient(CancelacionPortTypeClient.EndpointConfiguration.CancelacionHttpsSoap11Endpoint, endPointCancel);
        }
    }

    public void Dispose()
    {
        if (pac.State != CommunicationState.Closed && pac.State != CommunicationState.Closing)
        {
            pac.Close();
        }
    }

    public async IAsyncEnumerable<ResultadoTimbrado> Timbrar(ComprobanteAbstract comprobante, Dictionary<string, string> dicNamespaces)
    {
        logger.Info("Inicia timbrado");
        Encryption encription = new Encryption(appSettings, secure);
        string pass = encription.Decrypt(pacCfg.Pass);
        byte[] cfdi = comprobante.CFDIToXml(dicNamespaces);
        CFDICertificacion result = (await pac.timbrarAsync(pacCfg.User, pass, cfdi, zip: false)).@return;
        if (result.status == 200)
        {
            CFDIResultadoCertificacion[] resultados = result.resultados;
            foreach (CFDIResultadoCertificacion cfdiResult in resultados)
            {
                logger.Info($"{cfdiResult.status} - {cfdiResult.mensaje}");
                switch (cfdiResult.status)
                {
                    case 200:
                        yield return new ResultadoTimbrado
                        {
                            SelloSAT = cfdiResult.selloSAT,
                            CadenaOriginal = cfdiResult.cadenaOriginal,
                            CertificadoSAT = cfdiResult.certificadoSAT,
                            Cfdi = cfdiResult.cfdiTimbrado,
                            FechaTimbrado = cfdiResult.fechaTimbrado,
                            Mensaje = cfdiResult.mensaje,
                            QrCode = cfdiResult.qrCode,
                            Status = cfdiResult.status,
                            UUID = new Guid(cfdiResult.uuid),
                            VersionTFD = cfdiResult.versionTFD,
                            SeTimbro = true
                        };
                        break;
                    default:
                        yield return new ResultadoTimbrado
                        {
                            Status = cfdiResult.status,
                            Mensaje = cfdiResult.mensaje,
                            SeTimbro = false
                        };
                        break;
                }
            }
        }
        else
        {
            logger.Error($"{result.status} - {result.mensaje}");
            yield return new ResultadoTimbrado
            {
                Status = result.status,
                Mensaje = result.mensaje,
                SeTimbro = false
            };
        }
        logger.Info("Termina timbrado");
    }

    public Task<ResultadoCancelacion> Cancelar(Guid uuid, string rfc, string motivoCancelacion, string uuidSustitucion = "")
    {
        return Cancelar(uuid.ToString(), rfc, motivoCancelacion, uuidSustitucion);
    }

    public async Task<ResultadoCancelacion> Cancelar(string uuid, string rfc, string motivoCancelacion, string uuidSustitucion = "")
    {
        ResultadoCancelacion resultadoCancelacion = new ResultadoCancelacion();
        resultadoCancelacion.UUID = new Guid(uuid);

        try
        {
            Encryption encription = new Encryption(appSettings, secure);
            string pass = encription.Decrypt(pacCfg.Pass);
            byte[] csd = setting.CerPath.ReadBytes();
            byte[] key = setting.KeyPath.ReadBytes();
            string kpas = encription.Decrypt(setting.KeyPass);

            var response = await can.cancelarAsync(pacCfg.User, pass, rfc, new[] { $"{uuid}|{motivoCancelacion}|{uuidSustitucion}" }, csd, key, kpas, new KeyValue[] { });
            var result = response.@return;

            resultadoCancelacion.AcuseSAT = result.acuseSat;
            resultadoCancelacion.Mensaje = result.mensaje;
            resultadoCancelacion.Status = result.status;
        }
        catch (Exception ex)
        {
            logger.Error(ex);
            resultadoCancelacion.Status = -1;
            resultadoCancelacion.Mensaje = ex.Message;
        }

        return resultadoCancelacion;
    }

    public async Task<byte[]> GenerarRepresentacionImpresa(string uuid)
    {
        try
        {
            Encryption encription = new Encryption(appSettings, secure);
            string pass = encription.Decrypt(pacCfg.Pass);
            utils.ResponsePDF result = (await util.obtenerPDFAsync(pacCfg.User, pass, uuid, null, 0)).@return;
            if (result.status == 200)
            {
                return result.pdf;
            }
        }
        catch
        {
            throw;
        }
        return null;
    }

    public async Task<ResultadoEstatusCancelacion> GetStatus(string uuid)
    {
        Encryption encription = new Encryption(appSettings, secure);
        string pass = encription.Decrypt(pacCfg.Pass);
        var x = (await can.getStatusCancelacionAsincronaAsync(pacCfg.User, pass, uuid, null)).@return;
        return new ResultadoEstatusCancelacion
        {
            Estatus = x.status,
            Mensaje = x.mensaje,
            AcuseSat = x.acuseSat
        };
    }
}
