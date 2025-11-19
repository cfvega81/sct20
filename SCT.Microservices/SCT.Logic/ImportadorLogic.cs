using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Logic.Utils.Documents;
using Spire.Pdf.Exporting.XPS.Schema;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SCT.Logic
{
    public class ImportadorLogic : IImportadorLogic
    {
        private readonly ILogger<ImportadorLogic> logger;
        private readonly ISCTData data;
        private readonly ISettingLogic settingLogic;

        public ImportadorLogic(ILogger<ImportadorLogic> logger, ISCTData data, ISettingLogic settingLogic) => 
            (this.logger, this.data, this.settingLogic) = (logger, data, settingLogic);

        public async Task<int[]> ObtenerCuotasMigradas(int socioId)
        {
            return await data.ObtenerCuotasImportadas().Where(e => e.AlianzaSocioId == socioId).Select(e => e.AlianzaCuotaId).ToArrayAsync();
        }

        public async Task<ImportadorCuotaModel> ImportarCuotasAsync(ImportadorCuotaModel model, string token)
        {
            try
            {
                data.Begin();

                if (model.ImportarSocio)
                {
                    var socio = new Socio
                    {
                        AMaterno = model.SocioAlianza.ApellidoMaterno,
                        APaterno = model.SocioAlianza.ApellidoPaterno,
                        Nombre = model.SocioAlianza.Nombre,
                        Telefono = model.SocioAlianza.Telefono,
                        Rfc = model.SocioAlianza.RFC,
                        Calle = "Importado",
                        Ciudad = "Importado",
                        Colonia = "Importado",
                        Cp = "80000",
                        CreatedOn = System.DateTime.Now,
                        CuentaContable = "99999",
                        EMail = "importado@gmail.com",
                        Estado = "Importado",
                        Estatus = Estatus.Activa,
                        FechaNacimiento = System.DateTime.Now,
                        Localidad = "Importado",
                        Movil = "99999999",
                        NoExterior = "999",
                        NoInterior = string.Empty,
                        Pais = "Mexico",
                        RazonSocial = $"{model.SocioAlianza.Nombre.Trim()} {model.SocioAlianza.ApellidoPaterno.Trim()} {model.SocioAlianza.ApellidoMaterno.Trim()}",
                        RegimenFiscal = "612",
                        TokenCreate = token
                    };
                    await data.RegisterAsync(socio);
                    model.SocioId = socio.SocioId;
                }

                if (model.ImportarCamion)
                {
                    var placas = new List<string>();
                    for (int i = 0; i < 100; i++)
                        placas.Add(Guid.NewGuid().ToString().Split('-')[0]);

                    var placasdb = data.Query<Camion>().Select(e => e.Placas).ToList();
                    var esta_placa = from p in placas
                                     join pdb in placasdb on p equals pdb into gpdb
                                     from pg in gpdb.DefaultIfEmpty()
                                     where pg == null
                                     select p;

                    var numerosdb = data.Query<Camion>().Select(e => e.Numero).ToList();
                    var este_numero = from p in placas
                                     join pdb in numerosdb on p equals pdb into gpdb
                                     from pg in gpdb.DefaultIfEmpty()
                                     where pg == null
                                     select p;

                    var camion = new Camion
                    {
                        Modelo = "1980",
                        ClaveVehicular = "Importado",
                        Estatus = Estatus.Activa,
                        Numero = este_numero.First(),
                        Placas = esta_placa.First(),
                        TokenCreate = token
                    };
                    await data.RegisterAsync(camion);
                    model.CamionId = camion.CamionId;

                    var permiso = new Permiso
                    {
                        Estatus = Estatus.Activa,
                        Numero = camion.Numero,
                        TokenCreate = token,
                        CreatedOn = DateTime.Now,
                        AuthorizationId = 1
                    };
                    await data.RegisterAsync(permiso);
                    model.PermisoId = permiso.PermisoId;

                    var permisoCamion = new PermisoCamion
                    {
                        CamionId = camion.CamionId,
                        PermisoId = permiso.PermisoId
                    };
                    await data.RegisterAsync(permisoCamion);

                    var socioCamion = new SocioCamion
                    {
                        CamionId = camion.CamionId,
                        SocioId = model.SocioId.Value
                    };
                    await data.RegisterAsync(socioCamion);

                    var socioPermiso = new SocioPermiso
                    {
                        AuthorizationId = 1,
                        PermisoId = permiso.PermisoId,
                        SocioId = model.SocioId.Value,
                        Token = token
                    };
                    await data.RegisterAsync(socioPermiso);
                }
                else
                {
                    model.PermisoId = (from c in data.Query<Camion>()
                                       join cp in data.Query<PermisoCamion>() on c.CamionId equals cp.CamionId
                                       where c.CamionId == model.CamionId.Value
                                       select cp.PermisoId).First();
                }

                ContableModel contable = await settingLogic.ObtenerContable();

                foreach (var cuotaAlianza in model.Cuotas)
                {
                    var fecha = await data.ObtenerFechaAsync(cuotaAlianza.FechaCobro.Date);
                    var folio = await data.ObtenerSiguienteFolioAsync("CA", token, "Serie para cuotas importadas de alianza", "");
                    var cuota = new Cuota
                    {
                        Folio = folio.Folio,
                        Serie = folio.Serie,
                        PermisoId = model.PermisoId.Value,
                        Estatus = CuotaEstatus.Generada,
                        FechaRegistroId = fecha.DimensionFechaId,
                        HoraRegistro = cuotaAlianza.FechaCobro.TimeOfDay,
                        Importe = cuotaAlianza.Cantidad,
                        SocioId = model.SocioId.Value,
                        TipoCuota = CuotaTipo.Ordinaria,
                        Token = token,
                        Concepto = cuotaAlianza.Concepto
                    };
                    await data.RegisterAsync(cuota);

                    var cuotaImportada = new ImportadorCuota
                    {
                        AlianzaCuotaId = cuotaAlianza.CuotaDetalleId,
                        AlianzaSocioId = model.SocioAlianza.SocioId,
                        CreatedOn = DateTime.Now,
                        CuotaId = cuota.CuotaId,
                        TokenCreate = token
                    };
                    await data.RegisterAsync(cuotaImportada);
                }

                data.Commit();
            }
            catch (System.Exception ex)
            {
                logger.LogError(ex, "Importar cuotas de alianza.");
                data.Rollback();
                throw ex;
            }
            return model;
        }

    }
}
