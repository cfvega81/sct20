using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Win32.SafeHandles;
using NLog.LayoutRenderers.Wrappers;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading;
using System.Threading.Tasks;

namespace SCT.CorregirPlacas
{
    internal class CorrectorBackgroundService
    {
        private readonly ILogger<CorrectorBackgroundService> logger;
        private readonly IConfiguration configuration;
        private readonly ISCTData data;

        public CorrectorBackgroundService(
            ILogger<CorrectorBackgroundService> _logger,
            IConfiguration _configuration,
            ISCTData _data)
            => (logger, configuration, data) = (_logger, _configuration, _data);

        public async Task RunAsync()
        {
            logger.LogInformation("Iniciada");
            var sUuid = string.Empty;
            var dicCVD = new Dictionary<int, ContrareciboViajeDetalle>();
            try
            {

                var series = new string[] { "V", "E" };
                var q = data.Query<SCT.Common.Entities.Comprobante>().Where(e => series.Contains(e.Serie));
                //q = q.Where(e => e.UUID.ToString() == "93d1cd09-6f62-4a3a-9be3-da3cddfca8d2");
                var revisados = new List<Guid>();
                while (q.Where(e => !revisados.Contains(e.UUID)).Any())
                {
                    var uuids = q.Where(e => !revisados.Contains(e.UUID)).Select(e => e.UUID).Take(100).ToList();
                    revisados.AddRange(uuids);
                    foreach (var uuid in uuids)
                    {
                        sUuid = uuid.ToString();
                        var viajes =
                            data.Query<SCT.Common.Entities.ComprobanteViaje>().Where(e => e.UUID == uuid)
                            .Select(e => new Common.Entities.ComprobanteViaje
                            {
                                Camion = e.Camion,
                                CamionId = e.CamionId,
                                ClienteId = e.ClienteId,
                                ComprobanteViajeId = e.ComprobanteViajeId,
                                ContrareciboViajeDetalleId = e.ContrareciboViajeDetalleId,
                                ContrareciboViajeId = e.ContrareciboViajeId,
                                FechaRegistroId = e.FechaRegistroId,
                                HoraRegistro = e.HoraRegistro,
                                PermisoId = e.PermisoId,
                                Placas = String.Empty,
                                Rfc = String.Empty,
                                Socio = e.Socio,
                                SocioId = e.SocioId,
                                Token = e.Token,
                                UUID = e.UUID
                            })
                            .ToList();

                        var participantes = data.ObtenerComprobanteViaje(uuid.ToString()).ToList();

                        for (int i = 0; i < participantes.Count; i++)
                        {
                            var part = participantes[i];
                            part.CamionId =
                                viajes.Where(e => e.Placas == part.Placas).Select(e => e.CamionId)
                                .FirstOrDefault();
                            part.SocioId =
                                viajes.Where(e => e.Rfc == part.Rfc).Select(e => e.SocioId)
                                .FirstOrDefault();
                        }

                        var sinSocios = participantes.Where(e => e.SocioId == 0).ToList();
                        for (int i = 0; i < sinSocios.Count; i++)
                        {
                            var sinSocio = sinSocios[i];
                            sinSocio.SocioId =
                                viajes.Where(e => e.Socio.Rfc == sinSocio.Rfc).Select(e => e.SocioId)
                                .FirstOrDefault();
                        }

                        var sinCamiones = participantes.Where(e => e.CamionId == 0).ToList();
                        for (int i = 0; i < sinCamiones.Count; i++)
                        {
                            var sinCamion = sinCamiones[i];
                            sinCamion.CamionId =
                                viajes.Where(e => e.Camion.Placas == sinCamion.Placas).Select(e => e.CamionId)
                                .FirstOrDefault();
                        }

                        sinCamiones = participantes.Where(e => e.CamionId == 0).ToList();
                        for (int i = 0; i < sinCamiones.Count; i++)
                        {
                            var sinCamion = sinCamiones[i];
                            var porAsignar = from v in viajes
                                             join f in participantes on v.CamionId equals f.CamionId into g
                                             from gd in g.DefaultIfEmpty()
                                             where gd == null
                                             select v;
                            sinCamion.CamionId =
                                porAsignar.Where(e => e.SocioId == sinCamion.SocioId).Select(e => e.CamionId)
                                .FirstOrDefault();
                        }

                        for (int i = 0; i < viajes.Count; i++)
                        {
                            var viaje = viajes[i];
                            viaje.Placas =
                                participantes.Where(e => e.CamionId == viaje.CamionId).Select(e => e.Placas).FirstOrDefault();
                            viaje.Rfc =
                                participantes.Where(e => e.SocioId == viaje.SocioId).Select(e => e.Rfc).FirstOrDefault();
                        }

                        var sinPlacas = viajes.Where(e => string.IsNullOrWhiteSpace(e.Placas)).ToList();
                        var dic = new Dictionary<int, string>();
                        for (int i = 0; i < sinPlacas.Count; i++)
                        {
                            var sinPlaca = sinPlacas[i];
                            if (!dic.ContainsKey(sinPlaca.CamionId))
                            {
                                var placas =
                                    participantes.Where(e => e.SocioId == sinPlaca.SocioId).Select(e => e.Placas)
                                    .FirstOrDefault();
                                dic.Add(sinPlaca.CamionId, placas);
                            }
                            sinPlaca.Placas = dic[sinPlaca.CamionId];
                        }

                        foreach (var vc in viajes)
                        {
                            vc.Socio = null;
                            vc.Camion = null;

                            data.Untrack(vc);
                            await data.SaveAsync(vc, vc.ComprobanteViajeId);

                            if (!dicCVD.ContainsKey(vc.ContrareciboViajeDetalleId))
                            {
                                dicCVD.Add(
                                    vc.ContrareciboViajeDetalleId,
                                    data.Query<SCT.Common.Entities.ContrareciboViajeDetalle>().Where(e => e.ContrareciboViajeDetalleId == vc.ContrareciboViajeDetalleId).FirstOrDefault());
                            }
                            var cvd = dicCVD[vc.ContrareciboViajeDetalleId];
                            cvd.Rfc = vc.Rfc;
                            cvd.Placas = vc.Placas;

                            data.Untrack(cvd);
                            await data.SaveAsync(cvd, cvd.ContrareciboViajeDetalleId);
                        }

                        logger.LogInformation($"{uuid} con {viajes.Count} viajes fue corregido");
                    }
                }
                logger.LogInformation("Terminada con éxito");
            }
            catch (Exception ex)
            {
                logger.LogInformation($"{sUuid} aqui fallo");
                logger.LogError(ex, "Terminada con errores");
            }
        }
    }
}

