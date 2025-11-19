using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.DynamicLinq;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql.Bulk;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.TableFunctions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using System.Threading.Tasks;

namespace SCT.Data
{
    public class SCTData : BaseData, ISCTData, IReporteData
    {
        private readonly ILogger<SCTData> logger;
        public SCTData(ILogger<SCTData> logger, IConfiguration configuration) : base(configuration)
        {
            this.logger = logger;
        }

        #region Paginaciones

        #region Paginacion de Cuotas
        /// <summary>
        /// Task<PaginatedResponse<CuotaNoPagadaModel>> GetPaginatedAsync(PaginatedRequest request)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PaginatedResponse<CuotaNoPagadaModel>> ObtenerCuotasNoPagadasPaginadasAsync(PaginatedRequest request)
        {
            var q = from e in dc.ObtenerCuotasNoPagadas()
                    where true
                    select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "razonSocial", "" },
            { "rfc", "" }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "razonSocial", "like" },
            { "rfc", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => e);

        }

        /// <summary>
        /// Task<PaginatedResponse<CuotaPagadaModel>> GetPaginatedPagadasAsync(PaginatedRequest request)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PaginatedResponse<CuotaPagadaModel>> ObtenerCuotasPagadasPaginadasAsync(PaginatedRequest request)
        {
            IQueryable<CuotaPagadaModel> q = from e in dc.ObtenerCuotasPagadas()
                                             where true
                                             select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "folio", "" },
            { "razonSocial", "" },
            { "rfc", "" }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "folio", "=" },
            { "razonSocial", "like" },
            { "rfc", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (CuotaPagadaModel e) => e);

        }

        /// <summary>
        /// Task<PaginatedResponse<CuotaCanceladaModel>> GetPaginatedCanceladasAsync(PaginatedRequest request)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PaginatedResponse<CuotaCanceladaModel>> ObtenerCuotasCanceladasPaginadasAsync(PaginatedRequest request)
        {
            IQueryable<CuotaCanceladaModel> q = from e in dc.ObtenerCuotasCanceladas()
                                                where true
                                                select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "razonSocial", "" },
            { "rfc", "" }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "razonSocial", "like" },
            { "rfc", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (CuotaCanceladaModel e) => e);
        }
        #endregion

        #region Paginacion de Cajas
        public async Task<PaginatedResponse<CajaPaginated>> ObtenerCajasPaginadasAsync(PaginatedRequest request)
        {
            var q = from e in dc.ObtenerCajas()
                    where true
                    select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "concepto", "" },
            { "fecha", "" },
            { "tipo", "" }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "concepto", "like" },
            { "fecha", "between" },
            { "tipo", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => e);

        }
        #endregion

        #region Paginacion de Comprobantes
        public async Task<PaginatedResponse<ComprobanteNewModel>> ObtenerComprobantesPaginadosAsync(PaginatedRequest request)
        {
            ComprobanteEstatus[] estatus = new ComprobanteEstatus[2]
            {
            ComprobanteEstatus.Cancelada,
            ComprobanteEstatus.EnProcesoCancelacion
            };
            IQueryable<ComprobanteNewModel> q = from e in dc.ObtenerComprobantesNew()
                                             where !estatus.Contains(e.Estatus)
                                             select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "idReceptor", "" },
            { "folio", "" },
            { "razonSocial", "" },
            { "fecha", "" },
            { "atencion", "" },
            { "telefono", "" },
            { "total", "" }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "idReceptor", "=" },
            { "folio", "like" },
            { "razonSocial", "like" },
            { "fecha", "between" },
            { "atencion", "like" },
            { "telefono", "like" },
            { "total", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (ComprobanteNewModel e) => e);
        }
        public async Task<PaginatedResponse<object>> ExportarComprobantesAsync(PaginatedRequest request)
        {
            ComprobanteEstatus[] estatus = new ComprobanteEstatus[2] { ComprobanteEstatus.Cancelada, ComprobanteEstatus.EnProcesoCancelacion };
            ComprobantePagoEstatus[] estatusPago = new ComprobantePagoEstatus[2] { ComprobantePagoEstatus.Pagado, ComprobantePagoEstatus.SinPago };

            var q1 = from e in dc.ComprobantesPago
                     where estatusPago.Contains(e.Estatus)
                     group e by e.UUID_Comprobante into gpo
                     select new
                     {
                         UUID = gpo.Key,
                         Total = gpo.Sum(e => e.Total)
                     };

            IQueryable<object> q = from e in dc.ObtenerComprobantes()
                                   join f in q1 on e.Uuid equals f.UUID
                                   where !estatus.Contains(e.Estatus)
                                   select new
                                   {
                                       e.IdReceptor,
                                       e.Folio,
                                       e.RazonSocial,
                                       e.Fecha,
                                       e.Atencion,
                                       e.Telefono,
                                       e.Total,
                                       Pagado = f.Total,
                                       PorPagar = e.Total - f.Total
                                   };

            Dictionary<string, string> aliases = new Dictionary<string, string>        {
                { "idReceptor", "" },
                { "folio", "" },
                { "razonSocial", "" },
                { "fecha", "" },
                { "atencion", "" },
                { "telefono", "" },
                { "total", "" }
            };
            Dictionary<string, string> operators = new Dictionary<string, string>        {
                { "idReceptor", "=" },
                { "folio", "like" },
                { "razonSocial", "like" },
                { "fecha", "between" },
                { "atencion", "like" },
                { "telefono", "like" },
                { "total", "=" }
            };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (object e) => e);
        }

        public async Task<PaginatedResponse<ComprobanteModel>> ObtenerComprobantesCanceladosPaginadosAsync(PaginatedRequest request)
        {
            ComprobanteEstatus[] estatus = new ComprobanteEstatus[2]
            {
            ComprobanteEstatus.Cancelada,
            ComprobanteEstatus.EnProcesoCancelacion
            };
            IQueryable<ComprobanteModel> q = from e in dc.ObtenerComprobantes()
                                             where estatus.Contains(e.Estatus)
                                             select e;
            Dictionary<string, string> aliases = new Dictionary<string, string>
            {
                { "folio", "" },
                { "razonSocial", "" },
                { "fecha", "" },
                { "atencion", "" },
                { "telefono", "" },
                { "total", "" }
            };
            Dictionary<string, string> operators = new Dictionary<string, string>
            {
                { "folio", "like" },
                { "razonSocial", "like" },
                { "fecha", "between" },
                { "atencion", "like" },
                { "telefono", "like" },
                { "total", "" }
            };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (ComprobanteModel e) => e);
        }

        public async Task<PaginatedResponse<object>> ObtenerComprobantesNCPaginadosAsync(PaginatedRequest request)
        {
            Estatus[] estatus = new Estatus[2]
            {
            Estatus.Inactiva,
            Estatus.Activa
            };
            IQueryable<object> q = from nc in dc.NotasCredito
                                   join cnc in dc.ComprobantesNotaCredito on nc.NotaCreditoId equals cnc.NotaCreditoId
                                   join d in dc.DimensionFechas on nc.FechaGeneracionId equals d.DimensionFechaId
                                   join c in dc.Comprobantes on cnc.UUID_Comprobante equals c.UUID
                                   join cte in dc.Clientes on nc.ClienteId equals cte.ClienteId
                                   where estatus.Contains(nc.Estatus)
                                   select new
                                   {
                                       uuid = cnc.UUID_NotaCredito.ToString(),
                                       folio = nc.Folio + "-" + nc.Serie,
                                       folioComprobante = c.Folio + "-" + c.Serie,
                                       fecha = d.Fecha,
                                       razonSocial = cte.RazonSocial,
                                       subTotal = nc.SubTotal,
                                       total = nc.Total,
                                       estatus = nc.Estatus
                                   };
            Dictionary<string, string> aliases = new Dictionary<string, string>
            {
                { "folio", "" },
                { "folioComprobante", "" },
                { "fecha", "" },
                { "razonSocial", "" },
                { "total", "" },
                { "estatus", "" },
            };
            Dictionary<string, string> operators = new Dictionary<string, string>
            {
                { "folio", "like" },
                { "folioComprobante", "like" },
                { "fecha", "between" },
                { "razonSocial", "like" },
                { "total", "=" },
                { "estatus", "=" },
            };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (object e) => e);
        }

        #endregion

        #region Paginacion de Camiones
        public async Task<PaginatedResponse<CamionPaginated>> ObtenerCamionesPaginadosAsync(PaginatedRequest request)
        {
            IQueryable<Camion> q = dc.Camiones.Where((Camion e) => true);
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "numero", null },
            { "placas", null },
            { "clavevehicular", null },
            { "modelo", null }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "numero", "like" },
            { "placas", "like" },
            { "clavevehicular", "like" },
            { "modelo", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (Camion e) => new CamionPaginated
            {
                CamionId = e.CamionId,
                ClaveVehicular = e.ClaveVehicular,
                Modelo = e.Modelo,
                Numero = e.Numero,
                Placas = e.Placas,
                Estatus = e.Estatus
            });
        }

        #endregion

        #region Paginacion de Bancos
        public async Task<PaginatedResponse<BancoPaginated>> ObtenerBancosPaginadosAsync(PaginatedRequest request)
        {
            IQueryable<Banco> q = dc.Bancos.Where(e => true);
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "nombre", null },
            { "cuenta", null },
            { "estatus", null }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "nombre", "like" },
            { "cuenta", "like" },
            { "estatus", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => new BancoPaginated
            {
                BancoId = e.BancoId,
                Nombre = e.Nombre,
                Cuenta = e.Cuenta,
                Estatus = e.Estatus
            });
        }

        #endregion

        #region Paginacion de Permisos
        public async Task<PaginatedResponse<PermisoPaginated>> ObtenerPermisosPaginadosAsync(PaginatedRequest request)
        {
            IQueryable<Permiso> q = dc.Permisos.Where((Permiso e) => true);
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "numero", null },
            { "status", null }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "numero", "like" },
            { "status", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, (Permiso e) => new PermisoPaginated
            {
                Numero = e.Numero,
                PermisoId = e.PermisoId,
                Estatus = e.Estatus
            });
        }
        #endregion

        #region Paginacion de Viajes
        public async Task<PaginatedResponse<ContrareciboDetallePaginated>> ObtenerContrarecibosDetallePaginadosAsync(int id, PaginatedRequest request)
        {
            var q = from s in dc.ObtenerContrarecibosDetallePaginated()
                    where s.ContrareciboViajeId == id
                    select s;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "clienteId", null },
            { "socioId", null },
            { "folio", null },
            { "referencia", null },
            { "descripcion", null },
            { "estatus", null },
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "clienteId", "=" },
            { "socioId", "=" },
            { "folio", "like" },
            { "referencia", "like" },
            { "descripcion", "like" },
            { "estatus", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => e);
        }
        public async Task<PaginatedResponse<ContrareciboPaginated>> ObtenerContrarecibosPaginadosAsync(PaginatedRequest request)
        {
            var q = from s in dc.ObtenerContrarecibosPaginated()
                    select s;
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "clienteId", null },
            { "socioId", null },
            { "folio", null },
            { "socio", null },
            { "fecha", null },
            { "estatus", null },
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "clienteId", "=" },
            { "socioId", "=" },
            { "folio", "like" },
            { "socio", "like" },
            { "fecha", "between" },
            { "estatus", "=" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => e);
        }
        public async Task<PaginatedResponse<ViajePaginated>> ObtenerViajesPaginadosAsync(PaginatedRequest request)
        {
            var q = from s in dc.ObtenerViajes()
                    select new { s.ClienteId, s.Rfc, s.RazonSocial, s.NoViajes, s.Importe };
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "razonSocial", null },
            { "rfc", null }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "razonSocial", "like" },
            { "rfc", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => new ViajePaginated
            {
                RazonSocial = e.RazonSocial,
                Importe = e.Importe,
                NoViajes = e.NoViajes,
                Rfc = e.Rfc,
                ClienteId = e.ClienteId
            });
        }
        public async Task<PaginatedResponse<ViajeODTPaginated>> ObtenerODTViajesPaginadosAsync(PaginatedRequest request)
        {
            var q = from s in dc.ObtenerViajesODT()
                    select new { s.ClienteId, s.Rfc, s.RazonSocial, s.NoOdts, s.NoViajes, s.Importe };
            Dictionary<string, string> aliases = new Dictionary<string, string>
        {
            { "razonSocial", null },
            { "rfc", null }
        };
            Dictionary<string, string> operators = new Dictionary<string, string>
        {
            { "razonSocial", "like" },
            { "rfc", "like" }
        };
            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => new ViajeODTPaginated
            {
                RazonSocial = e.RazonSocial,
                Importe = e.Importe,
                NoOdts = e.NoOdts,
                NoViajes = e.NoViajes,
                Rfc = e.Rfc,
                ClienteId = e.ClienteId
            });
        }
        #endregion

        #region Paginacion de Liquidaciones
        public async Task<PaginatedResponse<LiquidacionPaginated>> ObtenerPaginadoLiquidacionesAsync(PaginatedRequest request)
        {
            var q = from liq in dc.ObtenerPaginadoLiquidaciones()
                    select liq;

            Dictionary<string, string> aliases = new Dictionary<string, string>
            {
                { "liquidacionId", null },
                { "folio", null },
                { "socioId", null },
                { "socio", null },
                { "fecha", null },
                { "estatus", null }
            };
            Dictionary<string, string> operators = new Dictionary<string, string>
            {
                { "liquidacionId", "=" },
                { "folio", "like" },
                { "socioId", "=" },
                { "socio", "like" },
                { "fecha", "between" },
                { "estatus", "=" }
            };

            return await new PaginatedData().GetPaginatedAsync(q, request, aliases, operators, e => e);
        }
        #endregion

        #endregion

        #region Cuotas
        public IQueryable<PermisoSinCuotaOrdinariaModel> ObtenerPermisosSinCuotaOrdinaria(DimensionFecha fecha)
        {
            return dc.ObtenerPermisosSinCuotaOrdinaria(fecha.DimensionFechaId);
        }
        public IQueryable<CuotaVencidaModel> ObtenerCuotasVencidas(DimensionFecha fecha, int diaVencimiento)
        {
            return dc.ObtenerCuotasVencidas(fecha.DimensionFechaId, diaVencimiento);
        }
        public IQueryable<CuotaPagadaDetalleModel> ObtenerCuotasPagadasDetalle()
        {
            return dc.ObtenerCuotasPagadasDetalle();
        }
        public IQueryable<Cuota> ObtenerCuotas()
        {
            return dc.Cuotas;
        }
        public IQueryable<CuotaPagada> ObtenerCuotasPagadas()
        {
            return dc.VistaCuotasPagadas();
        }
        public IQueryable<CuotaPorPagarModel> ObtenerCuotasPorPagar()
        {
            return dc.ObtenerCuotasPorPagar();
        }
        public IQueryable<CuotaPagadaDetalleSinComprobanteModel> ObtenerCuotasPagadasDetalleSinComprobante()
        {
            return dc.ObtenerCuotasPagadasDetalleSinComprobantes();
        }
        public IQueryable<CuotaCanceladaDetalleModel> ObtenerCuotasCanceladasDetalle()
        {
            return dc.ObtenerCuotasCanceladasDetalle();
        }
        public IQueryable<DashboardMensual> DashboardCuotasMensual()
        {
            return dc.DashboardCuotasMensual();
        }
        public async Task GuardarCuotasAsync(List<Cuota> cuotas)
        {
            NpgsqlBulkUploader uploader = new NpgsqlBulkUploader(dc);
            await uploader.InsertAsync(cuotas, InsertConflictAction.DoNothing());
        }
        public async Task ActualizarCuotasAsync(List<Cuota> cuotas)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;

            foreach (var cuota in cuotas)
            {
                dc.Entry(cuota).State = EntityState.Modified;
                if (cuota.FechaRegistro != null) dc.Entry(cuota.FechaRegistro).State = EntityState.Unchanged;
                if (cuota.Permiso != null) dc.Entry(cuota.Permiso).State = EntityState.Unchanged;
                if (cuota.Sesion != null) dc.Entry(cuota.Sesion).State = EntityState.Unchanged;
                if (cuota.Socio != null) dc.Entry(cuota.Socio).State = EntityState.Unchanged;
            }

            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public async Task ActualizarCuotasPagadasAsync(List<CuotaPagada> cuotas_pagadas)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;

            foreach (var cuota_pagada in cuotas_pagadas)
            {
                dc.Entry(cuota_pagada).State = EntityState.Modified;
                if (cuota_pagada.Autorizacion != null) dc.Entry(cuota_pagada.Autorizacion).State = EntityState.Unchanged;
                if (cuota_pagada.Caja != null) dc.Entry(cuota_pagada.Caja).State = EntityState.Unchanged;
                if (cuota_pagada.Cuota != null) dc.Entry(cuota_pagada.Cuota).State = EntityState.Unchanged;
                if (cuota_pagada.ReciboCuota != null) dc.Entry(cuota_pagada.ReciboCuota).State = EntityState.Unchanged;
            }

            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }

        public async Task GuardarCuotasPagadasCanceladasAsync(List<CuotaPagadaCancelada> cuotas_canceladas)
        {
            NpgsqlBulkUploader uploader = new NpgsqlBulkUploader(dc);
            await uploader.InsertAsync(cuotas_canceladas, InsertConflictAction.DoNothing());
        }
        public async Task GuardarCuotasCanceladasAsync(List<CuotaCancelada> cuotas_canceladas)
        {
            NpgsqlBulkUploader uploader = new NpgsqlBulkUploader(dc);
            await uploader.InsertAsync(cuotas_canceladas, InsertConflictAction.DoNothing());
        }
        public async Task GuardarReciboCuotaAsync(ReciboCuota recibo)
        {
            try
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = true;
                if (recibo.ReciboCuotaId > 0)
                {
                    dc.Entry(recibo).State = EntityState.Modified;
                    foreach (var cuotaPagada in recibo.CuotasPagadas)
                    {
                        dc.Entry(cuotaPagada).State = EntityState.Modified;
                    }
                }
                else
                {
                    dc.Entry(recibo).State = EntityState.Added;
                    foreach (var cuotaPagada in recibo.CuotasPagadas)
                    {
                        dc.Entry(cuotaPagada).State = EntityState.Added;
                    }
                }
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el recibo de cuota");
                throw;
            }
            finally
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = false;
            }
        }
        #endregion

        #region Fechas
        public async Task<DimensionFecha> ObtenerFechaAsync(DateTime fecha)
        {
            return await dc.DimensionFechas.Where(e => e.Fecha == fecha.Date).FirstOrDefaultAsync();
        }
        public async IAsyncEnumerable<DimensionFecha> ObtenerRangoFechasAsync(DateTime start, DateTime end)
        {
            while (start <= end)
            {
                yield return await ObtenerFechaAsync(start);
                start = start.AddMonths(1);
            }
        }
        #endregion

        #region Folios
        public async Task<FolioDetalle> ObtenerSiguienteFolioAsync(string serie, string token, string descripcion = "", string notas = "")
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            Folio folio = await dc.Folios.Where((Folio e) => e.Serie == serie).FirstOrDefaultAsync();
            bool esNuevo = folio == null;
            folio = folio ?? new Folio
            {
                Actual = 0,
                Siguiente = 1,
                Serie = serie,
                Descripcion = descripcion
            };
            while (true)
            {
                folio.Actual++;
                folio.Siguiente++;
                if (await dc.FoliosDetalle.Where((FolioDetalle e) => e.Folio == folio.Actual && e.Serie == folio.Serie).FirstOrDefaultAsync() == null)
                {
                    break;
                }
            }
            DimensionFecha fecha = await dc.DimensionFechas.Where((DimensionFecha e) => e.Fecha == DateTime.Today).FirstAsync();
            FolioDetalle folioDetalle = new FolioDetalle
            {
                Descripcion = Constants.Folios.EnProceso,
                Serie = folio.Serie,
                Folio = folio.Actual,
                HoraRegistro = DateTime.Now.TimeOfDay,
                FechaRegistroId = fecha.DimensionFechaId,
                Estatus = FolioEstatus.EnProceso,
                Notas = notas,
                Token = token
            };
            dc.Entry(folioDetalle).State = EntityState.Added;
            EntityEntry<Folio> entry = dc.Entry(folio);
            entry.State = (esNuevo ? EntityState.Added : EntityState.Modified);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
            return folioDetalle;
        }
        public async Task ActualizarFoliosAsync(List<FolioDetalle> folioDetalles)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            var folios = folioDetalles.Select(e => $"{e.Folio}-{e.Serie}").ToList();
            var _folioDetallesDB = await dc.FoliosDetalle.Where(e => folios.Contains(e.Folio + "-" + e.Serie)).ToListAsync();
            foreach (var folio in folioDetalles)
            {
                var _folio = _folioDetallesDB.Where(e => e.Folio == folio.Folio && e.Serie == folio.Serie).First();
                _folio.Estatus = folio.Estatus;
                _folio.Descripcion = Constants.Folios.ObtenerDescripcion(_folio.Estatus);
            }
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public async Task<FolioDetalle> ObtenerFolioAsync(int folio, string serie)
        {
            return await dc.FoliosDetalle.Where(e => e.Folio == folio && e.Serie == serie).FirstOrDefaultAsync();
        }
        #endregion

        #region Configuraciones
        public async Task<Setting> ObtenerConfiguracionAsync(string name)
        {
            IQueryable<Setting> q = dc.Settings.Where((Setting e) => e.Name.ToLower() == name.ToLower());
            return await q.FirstOrDefaultAsync();
        }
        public async Task GuardarConfiguracionAsync(Setting setting)
        {
            dc.Settings.Add(setting);
            await dc.SaveChangesAsync();
        }
        public async Task ActualizarConfiguracionAsync(Setting info, dynamic data)
        {
            info.Data = JsonDocument.Parse(JsonSerializer.Serialize(data));
            info.LastUpdate = DateTime.Now;
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            Setting _saved = await dc.Settings.FindAsync(info.SettingId);
            dc.Entry(_saved).CurrentValues.SetValues(info);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
        }
        #endregion

        #region Permisos
        public IQueryable<SocioPermisoModel> ObtenerSocioPermisoAsync()
        {
            return dc.ObtenerSociosPermisos();
        }
        public IQueryable<Permiso> ObtenerPermisos()
        {
            return dc.Permisos;
        }
        public IQueryable<Permiso> ObtenerPermisosAsignadosPorSocio(int socioId)
        {
            return from sp in dc.SociosPermisos
                   join p in dc.Permisos on sp.PermisoId equals p.PermisoId
                   join pc in dc.PermisosCamiones on p.PermisoId equals pc.PermisoId into pccol
                   from pcd in pccol.DefaultIfEmpty()
                   join c in dc.Camiones on pcd.CamionId equals c.CamionId into ccol
                   from cd in ccol.DefaultIfEmpty()
                   where sp.SocioId == socioId
                   select new Permiso
                   {
                       Estatus = p.Estatus,
                       Numero = cd != null ? $"{p.Numero} ({cd.Numero})" : p.Numero,
                       PermisoId = p.PermisoId
                   };
        }
        public async Task<Permiso> ObtenerPermisoAsync(int permisoId)
        {
            return await dc.Permisos.Where((Permiso e) => e.PermisoId == permisoId).FirstOrDefaultAsync();
        }
        public async Task<Socio> GetPartner(int permisoId)
        {
            return await (from sp in dc.SociosPermisos
                          join s in dc.Socios on sp.PermisoId equals s.SocioId
                          where sp.PermisoId == permisoId
                          select s).FirstOrDefaultAsync();
        }
        public IQueryable<Permiso> ObtenerPermisosSinAsignar()
        {
            return dc.Permisos.Where((Permiso p) => !dc.SociosPermisos.Select((SocioPermiso sp) => sp.PermisoId).Contains(p.PermisoId));
        }
        public IQueryable<PermisoSocioCamionModel> ObtenerPermisoSocioCamion()
        {
            return dc.ObtenerPermisoSocioCamion();
        }
        public async Task GuardarPermisoAsync(Permiso info)
        {
            info.CreatedOn = DateTime.Now;
            info.Estatus = Estatus.Activa;
            dc.Permisos.Add(info);
            await dc.SaveChangesAsync();
        }
        public async Task GuardarPermisosAsignadosASocioAsync(int socioId, int[] permisos, string token, int authId)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;

            var ids = permisos.ToList();

            IQueryable<SocioPermiso> permisosEliminados =
                dc.SociosPermisos
                .Where(e => e.SocioId == socioId && !ids.Contains(e.PermisoId));

            dc.RemoveRange(permisosEliminados);

            dc.AddRange(permisosEliminados.Select(e => new SocioPermisoEliminado
            {
                PermisoId = e.PermisoId,
                SocioId = e.SocioId,
                Token = e.Token,
                RegisterAuthorizationId = e.AuthorizationId,
                AuthorizationId = authId
            }));

            List<int> permisosExistentes =
                await (from e in dc.SociosPermisos
                       where e.SocioId == socioId && ids.Contains(e.PermisoId)
                       select e.PermisoId).ToListAsync();

            IEnumerable<SocioPermiso> permisosNuevos =
                ids.Where(e => !permisosExistentes.Contains(e)).
                Select(e => new SocioPermiso
                {
                    PermisoId = e,
                    SocioId = socioId,
                    Token = token,
                    AuthorizationId = authId
                });
            dc.AddRange(permisosNuevos);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public async Task ActualizarPermisoAsync(Permiso info)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            Permiso _saved = await dc.Permisos.FindAsync(info.PermisoId);
            info.TokenCreate = _saved.TokenCreate;
            dc.Entry(_saved).CurrentValues.SetValues(info);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        #endregion

        #region Cajas
        public async Task GuardarCajasAsync(List<Caja> cajas)
        {
            NpgsqlBulkUploader uploader = new NpgsqlBulkUploader(dc);
            await uploader.InsertAsync(cajas, InsertConflictAction.DoNothing());
        }
        public async Task GuardarCajaAsync(Caja caja)
        {
            try
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = true;
                dc.Entry(caja).State = EntityState.Added;
                if (caja.FechaRegistro != null) dc.Entry(caja.FechaRegistro).State = EntityState.Unchanged;
                if (caja.Sesion != null) dc.Entry(caja.Sesion).State = EntityState.Unchanged;
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el movimiento de caja");
                throw;
            }
            finally
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = false;
            }
        }
        public async Task ActualizarCajasAsync(List<Caja> cajas)
        {
            try
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = true;
                foreach (var caja in cajas)
                {
                    dc.Entry(caja).State = EntityState.Modified;
                    if (caja.FechaRegistro != null) dc.Entry(caja.FechaRegistro).State = EntityState.Unchanged;
                    if (caja.Sesion != null) dc.Entry(caja.Sesion).State = EntityState.Unchanged;
                }
                await dc.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al guardar el movimiento de caja");
                throw;
            }
            finally
            {
                dc.ChangeTracker.AutoDetectChangesEnabled = false;
            }
        }
        #endregion

        #region Viajes 
        public IQueryable<DashboardMensual> DashboardViajesMensual()
        {
            return dc.DashboardViajesMensual();
        }
        public IQueryable<BuscarContrareciboModel> BuscarContrarecibos()
        {
            return dc.BuscarContrarecibos();
        }
        public IQueryable<BuscarContrarecibo2Model> BuscarContrarecibos2()
        {
            return dc.BuscarContrarecibos2();
        }
        public IQueryable<OrdenTrabajoModel> ObtenerOrdenesTrabajo()
        {
            return dc.ObtenerOrdenesTrabajo();
        }
        public async Task<OrdenTrabajo> ObtenerOrdenTrabajoAsync(int id)
        {
            IQueryable<OrdenTrabajoDetalle> query = from otd in dc.OrdenesTrabajoDetalle
                                                    join cv in dc.ContrarecibosViaje on otd.ContrareciboViajeId equals cv.ContrareciboViajeId
                                                    join cvd in dc.ContrarecibosViajeDetalle on otd.ContrareciboViajeDetalleId equals cvd.ContrareciboViajeDetalleId
                                                    where otd.OrdenTrabajoId == id
                                                    select new OrdenTrabajoDetalle
                                                    {
                                                        ContrareciboViaje = new ContrareciboViaje
                                                        {
                                                            Cantidad = cv.Cantidad,
                                                            ClienteId = cv.ClienteId,
                                                            ContrareciboViajeId = cv.ContrareciboViajeId,
                                                            Descripcion = cv.Descripcion,
                                                            Estatus = cv.Estatus,
                                                            FechaRegistro = cv.FechaRegistro,
                                                            FechaRegistroId = cv.FechaRegistroId,
                                                            Folio = cv.Folio,
                                                            HoraRegistro = cv.HoraRegistro,
                                                            ImpuestosRetenidos = cv.ImpuestosRetenidos,
                                                            ImpuestosTrasladados = cv.ImpuestosTrasladados,
                                                            PrecioUnidad = cv.PrecioUnidad,
                                                            Serie = cv.Serie,
                                                            Socio = cv.Socio,
                                                            SocioId = cv.SocioId,
                                                            SubTotal = cv.SubTotal,
                                                            Total = cv.Total
                                                        },
                                                        ContrareciboViajeDetalle = new ContrareciboViajeDetalle
                                                        {
                                                            Camion = cvd.Camion,
                                                            CamionId = cvd.CamionId,
                                                            Cantidad = cvd.Cantidad,
                                                            ClienteId = cvd.ClienteId,
                                                            ContrareciboViajeDetalleId = cvd.ContrareciboViajeDetalleId,
                                                            ContrareciboViajeId = cvd.ContrareciboViajeId,
                                                            Descripcion = cvd.Descripcion,
                                                            Estatus = cvd.Estatus,
                                                            FechaRegistroId = cvd.FechaRegistroId,
                                                            SubTotal = cvd.SubTotal,
                                                            Referencia = cvd.Referencia,
                                                            Permiso = cvd.Permiso,
                                                            PermisoId = cvd.PermisoId,
                                                            PrecioUnidad = cvd.PrecioUnidad,
                                                            SocioId = cvd.SocioId
                                                        },
                                                        ContrareciboViajeDetalleId = cvd.ContrareciboViajeDetalleId,
                                                        OrdenTrabajoDetalleId = otd.OrdenTrabajoDetalleId,
                                                        ContrareciboViajeId = cv.ContrareciboViajeId,
                                                        OrdenTrabajoId = otd.OrdenTrabajoId
                                                    };
            OrdenTrabajo odt = await dc.OrdenesTrabajo.Where((OrdenTrabajo e) => e.OrdenTrabajoId == id).FirstOrDefaultAsync();
            List<OrdenTrabajoDetalle> odtd = await query.ToListAsync();
            List<OrdenTrabajoImpuesto> odti = await dc.OrdenesTrabajoImpuestos.Where((OrdenTrabajoImpuesto e) => e.OrdenTrabajoId == id).ToListAsync();
            OrdenTrabajo ordenTrabajo = odt;
            ordenTrabajo.FechaRegistro = await dc.DimensionFechas.Where((DimensionFecha e) => e.DimensionFechaId == odt.FechaRegistroId).FirstAsync();
            odt.Impuestos = odti;
            odt.Detalle = odtd;
            odt.Impuestos = odt.Impuestos.Select(delegate (OrdenTrabajoImpuesto e)
            {
                e.OrdenTrabajo = null;
                return e;
            }).ToList();
            return odt;
        }
        public async Task GuardarContrareciboAsync(ContrareciboViaje entity)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            if (entity.ContrareciboViajeId > 0)
            {

                { //Detalles
                    var detallesId = entity.Detalle.Where(e => e.ContrareciboViajeDetalleId > 0 && e.Estatus == Estatus.Activa).Select(e => e.ContrareciboViajeDetalleId).ToList();
                    var qRemove = dc.ContrarecibosViajeDetalle.Where(e => e.ContrareciboViajeId == entity.ContrareciboViajeId && !detallesId.Contains(e.ContrareciboViajeDetalleId));
                    foreach (var removed in qRemove)
                    {
                        removed.Estatus = Estatus.Inactiva;
                        dc.Entry(removed).State = EntityState.Modified;
                    }
                    var qModify = dc.ContrarecibosViajeDetalle.Where(e => e.ContrareciboViajeId == entity.ContrareciboViajeId && detallesId.Contains(e.ContrareciboViajeDetalleId));
                    foreach (var modified in qModify)
                    {
                        var local = entity.Detalle.Where(e => e.ContrareciboViajeDetalleId == modified.ContrareciboViajeDetalleId).First();
                        modified.CamionId = local.CamionId;
                        modified.Cantidad = local.Cantidad;
                        modified.Descripcion = local.Descripcion;
                        modified.ImpuestosRetenidos = local.ImpuestosRetenidos;
                        modified.ImpuestosTrasladados = local.ImpuestosTrasladados;
                        modified.PermisoId = local.PermisoId;
                        modified.PrecioUnidad = local.PrecioUnidad;
                        modified.Referencia = local.Referencia;
                        modified.SubTotal = local.SubTotal;
                        modified.Total = local.Total;
                        modified.Rfc = local.Rfc;
                        modified.Placas = local.Placas;
                        dc.Entry(modified).State = EntityState.Modified;
                    }
                    foreach (var added in entity.Detalle.Where(e => e.ContrareciboViajeDetalleId == 0))
                    {
                        added.ContrareciboViajeId = entity.ContrareciboViajeId;
                        dc.Entry(added).State = EntityState.Added;
                    }
                }

                { //Impuestos
                    var qRemove = dc.ContrarecibosViajeImpuesto.Where(e => e.ContrareciboViajeId == entity.ContrareciboViajeId);
                    foreach (var removed in qRemove)
                    {
                        dc.Entry(removed).State = EntityState.Deleted;
                    }

                    foreach (var addedDet in entity.Impuestos)
                    {
                        addedDet.ContrareciboViajeId = entity.ContrareciboViajeId;
                        dc.Entry(addedDet).State = EntityState.Added;
                    }
                }

                var dbItem = await dc.ContrarecibosViaje.Where(e => e.ContrareciboViajeId == entity.ContrareciboViajeId).FirstAsync();
                dbItem.Cantidad = entity.Cantidad;
                dbItem.Descripcion = entity.Descripcion;
                dbItem.ImpuestosRetenidos = entity.ImpuestosRetenidos;
                dbItem.ImpuestosTrasladados = entity.ImpuestosTrasladados;
                dbItem.PrecioUnidad = entity.PrecioUnidad;
                dbItem.SubTotal = entity.SubTotal;
                dbItem.Total = entity.Total;
                dc.Entry(dbItem).State = EntityState.Modified;
            }
            else
            {
                dc.Entry(entity).State = EntityState.Added;
                foreach (ContrareciboViajeDetalle entityDetail in entity.Detalle)
                {
                    dc.Entry(entityDetail).State = EntityState.Added;
                }
                foreach (ContrareciboViajeImpuesto entityTax in entity.Impuestos)
                {
                    dc.Entry(entityTax).State = EntityState.Added;
                }
            }
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public async Task CancelarContrareciboViajeAsync(int contrareciboId, MotivoCancelacionModel motivo, string token)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            if (dc.ContrarecibosViajeCancelados.Where(e => e.ContrareciboViajeId == contrareciboId).Any())
            {
                var canceled = await dc.ContrarecibosViaje.FindAsync(contrareciboId);
                canceled.Estatus = Estatus.Inactiva;
                await dc.SaveChangesAsync();
                throw new Exception("El contrarecibo ya está cancelado");
            }

            var q = from c in dc.Comprobantes
                    join cv in dc.ComprobantesViaje on c.UUID equals cv.UUID
                    where cv.ContrareciboViajeId == contrareciboId
                    && c.Estatus == ComprobanteEstatus.Generada
                    select c;

            if (q.Any())
            {
                throw new Exception("El contrarecibo ya está facturado, debe cancelar el comprobante para poder cancelar el contrarecibo.");
            }

            var fecha = DateTime.Now;
            var fechaInfo = await ObtenerFechaAsync(fecha.Date);

            var toCancel = await dc.ContrarecibosViaje.FindAsync(contrareciboId);
            toCancel.Estatus = Estatus.Inactiva;

            var entity = new ContrareciboViajeCancelado
            {
                ContrareciboViajeId = contrareciboId,
                FechaCancelacionId = fechaInfo.DimensionFechaId,
                HoraCancelacion = fecha.TimeOfDay,
                Motivo = motivo.Motivo,
                Token = token
            };

            var detalle = await dc.ContrarecibosViajeDetalle.Where(e => e.ContrareciboViajeId == contrareciboId).ToListAsync();
            foreach (var item in detalle)
            {
                item.Estatus = Estatus.Inactiva;
                dc.Entry(item).State = EntityState.Modified;
            }

            dc.Entry(entity).State = EntityState.Added;

            await dc.SaveChangesAsync();
        }

        public async Task GuardarOdtAsync(OrdenTrabajo entity)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            dc.Entry(entity).State = EntityState.Added;
            foreach (OrdenTrabajoDetalle entityDetail in entity.Detalle)
            {
                dc.Entry(entityDetail).State = EntityState.Added;
            }
            foreach (OrdenTrabajoImpuesto entityTax in entity.Impuestos)
            {
                dc.Entry(entityTax).State = EntityState.Added;
            }
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public async Task<ContrareciboViaje> ObtenerContrarecibo(int id)
        {
            return await dc.ContrarecibosViaje
                .Include("Detalle")
                .Include("Detalle.Camion")
                .Include("Detalle.Permiso")
                .Include("Detalle.Comprobantes")
                .Include("Detalle.Comprobantes.Comprobante")
                .Include("Cliente")
                .Include("Socio")
                .Include("Impuestos")
                .Where(e => e.ContrareciboViajeId == id)
                .FirstOrDefaultAsync();
        }

        public IQueryable<ObtenerConciliacionViajeModel> ObtenerConciliacionViaje()
        {
            return dc.ObtenerConciliacionViajes();
        }

        #endregion

        #region Comprobantes
        public IQueryable<BuscarComprobanteModel> BuscarComprobantes()
        {
            return dc.BuscarComprobantes();
        }
        public IQueryable<BuscarComprobanteModel> BuscarComprobantesSinViaje()
        {
            return from cp in dc.ObtenerComprobantesPorte()
                   join c in dc.Comprobantes on cp.uuid equals c.UUID
                   join df in dc.DimensionFechas on c.FechaRegistroId equals df.DimensionFechaId
                   join ct in dc.Clientes on c.ReceptorRfc equals ct.Rfc
                   select new BuscarComprobanteModel
                   {
                       Uuid = c.UUID,
                       Folio = c.Folio,
                       Serie = c.Serie,
                       Id = ct.ClienteId,
                       RazonSocial = ct.RazonSocial,
                       Estatus = c.Estatus,
                       EstatusPago = ComprobantePagoEstatus.SinPago,
                       MetodoPago = c.MetodoPago,
                       FormaPago = c.FormaPago,
                       Notas = c.Notas,
                       Fecha = df.Fecha,
                       FechaTimbrado = c.FechaTimbrado.Value,
                       TipoComprobante = c.TipoComprobante,
                       Version = c.Version,
                       SubTotal = c.SubTotal,
                       ImpuestosRetenidos = c.ImpuestosRetenidos,
                       ImpuestosTrasladados = c.ImpuestosTrasladados,
                       Total = c.Total,
                       Pagado = 0,
                       PorPagar = c.Total
                   };
        }
        public IQueryable<PagosComprobanteModel> ObtenerComprobantesPagosDetalle()
        {
            return dc.ObtenerComprobantesPagosDetalle();
        }
        public IQueryable<ComprobanteViajeModel> ObtenerComprobanteViaje(string uuid)
        {
            return dc.ObtenerComprobanteViaje(uuid);
        }
        #endregion

        #region Camiones
        public IQueryable<Camion> ObtenerCamiones()
        {
            return dc.Camiones;
        }

        public IQueryable<Camion> ObtenerCamionesAsignados(int id)
        {
            return from sc in dc.SociosCamiones
                   join c in dc.Camiones on sc.CamionId equals c.CamionId
                   where sc.SocioId == id
                   select c;
        }

        public async Task<Camion> ObtenerDatosCamionAsync(Camion camion)
        {
            var q = from pc in dc.PermisosCamiones
                    join p in dc.Permisos on pc.PermisoId equals p.PermisoId
                    where pc.CamionId == camion.CamionId
                    select p;

            var permiso = await q.SingleOrDefaultAsync();

            permiso.PermisosCamiones = null;

            camion.PermisosCamiones = new List<PermisoCamion>
            {
                new PermisoCamion
                {
                    Permiso = permiso
                }
            };

            return camion;
        }

        public async Task<Camion> ObtenerCamionAsync(int id)
        {
            return await dc.Camiones.Where((Camion e) => e.CamionId == id).FirstOrDefaultAsync();
        }

        public IQueryable<Camion> ObtenerCamionesSinAsignar()
        {
            return dc.Camiones.Where((Camion c) => !dc.SociosCamiones.Select((SocioCamion sc) => sc.CamionId).Contains(c.CamionId));
        }

        public async Task GuardarCamionAsync(Camion info)
        {
            info.CreatedOn = DateTime.Now;
            info.Estatus = Estatus.Activa;
            dc.Camiones.Add(info);
            await dc.SaveChangesAsync();
        }

        public async Task AsignarCamionesASocio(int socioId, SaveTruck[] camiones)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            var camionesdb = dc.SociosCamiones.Where((SocioCamion e) => e.SocioId == socioId);
            var camionesdbId = await camionesdb.Select(e => e.CamionId).ToListAsync();
            dc.RemoveRange(camionesdb);

            var permisosdb = dc.PermisosCamiones.Where(e => camionesdbId.Contains(e.CamionId));
            dc.RemoveRange(permisosdb);

            var camionesnew = camiones.Select(e => new SocioCamion
            {
                CamionId = e.CamionId,
                SocioId = socioId
            });

            var permisosnew = camiones.Select(e => new PermisoCamion
            {
                PermisoId = e.PermisoId,
                CamionId = e.CamionId
            });

            dc.AddRange(camionesnew);
            dc.AddRange(permisosnew);

            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }

        public async Task ActualizarCamionAsync(Camion info)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            Camion _saved = await dc.Camiones.FindAsync(info.CamionId);
            info.TokenCreate = _saved.TokenCreate;
            dc.Entry(_saved).CurrentValues.SetValues(info);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        #endregion

        #region Bancos
        public IQueryable<Banco> ObtenerBancos()
        {
            return dc.Bancos;
        }

        public async Task<Banco> ObtenerBancoAsync(int id)
        {
            return await dc.Bancos.Where(e => e.BancoId == id).FirstOrDefaultAsync();
        }

        public async Task GuardarBancoAsync(Banco info)
        {
            info.CreatedOn = DateTime.Now;
            info.Estatus = Estatus.Activa;
            dc.Bancos.Add(info);
            await dc.SaveChangesAsync();
        }

        public async Task ActualizarBancoAsync(Banco info)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;
            Banco _saved = await dc.Bancos.FindAsync(info.BancoId);
            info.TokenCreate = _saved.TokenCreate;
            dc.Entry(_saved).CurrentValues.SetValues(info);
            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        #endregion

        #region Facturacion Electronica
        public IQueryable<CodeNameItem> ObtenerCatalogoFE(string code, string name, string type, string stype, string ver)
        {
            return dc.ObtenerFECatalog(code, name, type, stype, ver);
        }
        #endregion

        #region Liquidaciones
        public async Task CancelarLiquidacionAsync(LiquidacionCancelada entity)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;

            dc.Entry(entity).State = EntityState.Added;
            dc.Entry(entity.Liquidacion).State = EntityState.Modified;

            if (entity.Liquidacion.Poliza != null)
            {
                dc.Entry(entity.Liquidacion.Poliza).State = EntityState.Modified;
            }

            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }
        public IQueryable<ObtenerPagoComprobanteModel> ObtenerPagosComprobantes()
        {
            return dc.ObtenerPagosComprobantes();
        }
        public IQueryable<ObtenerParticipacionViajeModel> ObtenerParticipacionViajes()
        {
            return dc.ObtenerParticipacionViajes();
        }
        public IQueryable<ObtenerLiquidacionPorGenerarModel> ObtenerLiquidacionesPorGenerar(int? clienteId = null, int? socioId = null, int? fechaPagoId = null)
        {
            return dc.ObtenerLiquidacionesPorGenerar(clienteId, socioId, fechaPagoId);
        }
        public async Task RegistrarLiquidacionesAsync(List<Liquidacion> liquidaciones)
        {
            dc.ChangeTracker.AutoDetectChangesEnabled = true;

            foreach (var liquidacion in liquidaciones)
            {
                dc.Entry(liquidacion).State = EntityState.Added;
                dc.Entry(liquidacion.Datos).State = EntityState.Added;
                foreach (var comp in liquidacion.Comprobantes)
                {
                    dc.Entry(comp).State = EntityState.Added;
                    foreach (var dedu in comp.Deducciones)
                    {
                        dc.Entry(dedu).State = EntityState.Added;

                        foreach (var nc in dedu.LiquidacionesNotaCredito)
                        {
                            dc.Entry(nc).State = EntityState.Added;
                        }
                    }
                    foreach (var impu in comp.Impuestos)
                    {
                        dc.Entry(impu).State = EntityState.Added;
                    }
                    foreach (var deta in comp.Detalle)
                    {
                        dc.Entry(deta).State = EntityState.Added;
                    }
                }
            }

            await dc.SaveChangesAsync();
            dc.ChangeTracker.AutoDetectChangesEnabled = false;
        }

        public async Task<Liquidacion> ObtenerLiquidacionPorId(int id)
        {
            var liquidacion = await dc.Liquidaciones.Where(e => e.LiquidacionId == id).FirstOrDefaultAsync();
            liquidacion.Datos = await dc.LiquidacionesDatos.Where(e => e.LiquidacionId == id).FirstOrDefaultAsync();
            liquidacion.Poliza = await dc.LiquidacionesPolizas.Where(e => e.LiquidacionId == id).FirstOrDefaultAsync();
            liquidacion.Comprobantes = await dc.LiquidacionesComprobantes.Where(e => e.LiquidacionId == id).ToListAsync();
            var deducciones = await dc.LiquidacionesDeducciones.Where(e => e.LiquidacionId == id).ToListAsync();
            var impuestos = await dc.LiquidacionesImpuestos.Where(e => e.LiquidacionId == id).ToListAsync();
            var detalles = await dc.LiquidacionesComprobantesDetalle
                .Include("ContrareciboViajeDetalle")
                .Include("ContrareciboViajeDetalle.ContrareciboViaje")
                .Where(e => e.LiquidacionId == id).ToListAsync();
            foreach (var item in liquidacion.Comprobantes)
            {
                item.Liquidacion = null;
                item.Deducciones = deducciones.Where(e => e.LiquidacionComprobanteId == item.LiquidacionComprobanteId).ToList();
                foreach (var ded in item.Deducciones)
                {
                    ded.Liquidacion = null;
                    ded.LiquidacionComprobante = null;
                }
                item.Impuestos = impuestos.Where(e => e.LiquidacionComprobanteId == item.LiquidacionComprobanteId).ToList();
                foreach (var imp in item.Impuestos)
                {
                    imp.Liquidacion = null;
                    imp.LiquidacionComprobante = null;
                }
                item.Detalle = detalles.Where(e => e.LiquidacionComprobanteId == item.LiquidacionComprobanteId).ToList();
                foreach (var det in item.Detalle)
                {
                    det.ContrareciboViajeDetalle.ContrareciboViaje.Detalle = null;
                    det.Liquidacion = null;
                    det.LiquidacionComprobante = null;
                }
            }
            liquidacion.Datos.Liquidacion = null;
            if (liquidacion.Poliza != null) liquidacion.Poliza.Liquidacion = null;

            return liquidacion;
        }

        public IQueryable<BuscarLiquidacionModel> BuscarLiquidaciones()
        {
            return dc.BuscarLiquidaciones();
        }

        public IQueryable<FnProcesoLiquidacionModel> FnProcesoLiquidacion(int psocioid, int pclienteid, Guid puuid)
        {
            return dc.FnProcesoLiquidacion(psocioid, pclienteid, puuid);
        }

        public IQueryable<ViajesPorLiquidarModel> ObtenerViajesPorLiquidar()
        {
            return from cp in dc.ComprobantesPago.Where(e => e.Estatus == ComprobantePagoEstatus.Pagado)
                   join cv in dc.ComprobantesViaje on cp.UUID_Comprobante equals cv.UUID
                   join c in dc.Comprobantes.Where(e => e.Estatus == ComprobanteEstatus.Generada) on cp.UUID_Pago equals c.UUID
                   join f in dc.DimensionFechas on cp.FechaPagoId equals f.DimensionFechaId
                   join _lcd in dc.LiquidacionesComprobantesDetalle.Where(e => e.Liquidacion.Estatus == Estatus.Activa) 
                   on new { a = cp.ComprobantePagoId, b = cv.ContrareciboViajeDetalleId } equals new { a = _lcd.ComprobantePagoId, b = _lcd.ContrareciboViajeDetalleId }  into lcdjoin
                   from lcd in lcdjoin.DefaultIfEmpty()
                   where lcd == null
                   && cp.Comprobante.Estatus == ComprobanteEstatus.Generada
                   && cv.ContrareciboViaje.Estatus == Estatus.Activa
                   && cv.ContrareciboViajeDetalle.Estatus == Estatus.Activa
                   select new ViajesPorLiquidarModel
                   {
                       uuid_factura = cp.UUID_Comprobante,
                       folio_factura = cp.Comprobante.Folio,
                       uuid_pago = cp.UUID_Pago,
                       folio_pago = c.Folio,
                       pago_id = cp.ComprobantePagoId,
                       cliente_id = cv.ClienteId,
                       socio_id = cv.SocioId,
                       fecha_pago = f.Fecha,
                       viaje_id = cv.ContrareciboViajeDetalleId,
                       pago_sub_total = cp.Importe,
                       pago_traslados = cp.Traslados,
                       pago_retenciones = cp.Retenciones,
                       pago_total = cp.Total,
                       factura_total = cp.Comprobante.Total
                   };
        }
        #endregion

        #region Importador
        public IQueryable<ImportadorCuota> ObtenerCuotasImportadas()
        {
            return dc.ImportadorCuotas;
        }
        #endregion

        #region Reportes
        public IQueryable<FnReporteCuotaNoPagadaModel> FnReporteCuotasNoPagadas()
        {
            return dc.FnReporteCuotasNoPagadas();
        }
        public IQueryable<FnReporteSocioDeudor> FnReporteSociosDeudores(int? p_socio_id, DateTime? p_fecha_desde, DateTime? p_fecha_hasta)
        {
            return dc.FnReporteSociosDeudores(p_socio_id, p_fecha_desde, p_fecha_hasta);
        }
        #endregion

        #region Notas de Credito 
        public async Task EliminarViajesPorNC(int notaCreditoId)
        {
            var rvnc = await dc.RelacionViajesNotasCredito.Where(e => e.NotaCreditoId == notaCreditoId).ToListAsync();
            dc.RemoveRange(rvnc);
            await dc.SaveChangesAsync();
        }

        #endregion

        #region Funciones
        public IQueryable<ComprobanteConfigModel> FEComprobantesConfig(Guid uuid)
        {
            return dc.FnComprobantesConfig(uuid);
        }

        public async Task<PaginatedResponse<ObtenerMonitorCancelacion>> FnObtenerMonitorCancelacion(PaginatedRequest request)
        {
            var q = from mon in dc.FnObtenerMonitorCancelacion()
                    select mon;

            Dictionary<string, string> aliases = new Dictionary<string, string>
            {
                { "folio", null },
                { "razonSocial", null },
                { "rfc", null },
                { "estatus", null },
                { "mensaje", null },
                { "fecha", null },
            };
            Dictionary<string, string> operators = new Dictionary<string, string>
            {
                { "folio", "like" },
                { "razonSocial", "like" },
                { "rfc", "like" },
                { "estatus", "="},
                { "mensaje", "like" },
                { "fecha", "between"},
            };

            return await new PaginatedData().GetPaginatedAsync(q, request, aliases,operators, e => e);
        }

        public IQueryable<ObtenerMonitorCancelacionDetalle> FnObtenerMonitorCancelacionDetalle(Guid puuid)
        {
            return dc.FnObtenerMonitorCancelacionDetalle(puuid);
        }
        #endregion
    }
}
