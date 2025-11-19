using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Pagination;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using SCT.Logic.Utils;
using SCT.Logic.Utils.Documents;
using SCT.Logic.Utils.Imports;

namespace SCT.Logic;

public class SocioLogic : ISocioLogic
{
    private readonly ISocioData data;
    private readonly AppSettings appSettings;
    private readonly ISCTData sctData;
    private readonly ILogger<SocioLogic> logger;


    public SocioLogic(ILogger<SocioLogic> logger, ISocioData data, ISCTData sctData, AppSettings appSettings)
    {
        this.data = data;
        this.appSettings = appSettings;
        this.sctData = sctData;
        this.logger = logger;
    }

    public GenericResponse<IEnumerable<Socio>> GetAll()
    {
        return new GenericResponse<IEnumerable<Socio>>
        {
            Data = data.GetAll(),
            Message = "Socios obtenidos.",
            Status = true
        };
    }

    public async Task<GenericResponse<Socio>> GetAsync(int id)
    {
        Socio employee = await (from e in data.GetAll()
                                where e.SocioId == id
                                select e).FirstOrDefaultAsync();
        if (employee == null)
        {
            return (GenericResponse<Socio>)new GenericResponse
            {
                Status = false,
                Message = "Socio no encontrado."
            };
        }
        return new GenericResponse<Socio>
        {
            Status = true,
            Message = "Socio encontrado.",
            Data = employee
        };
    }

    public async Task<PaginatedResponse<SocioPaginated>> GetPaginatedAsync(PaginatedRequest request)
    {
        return await data.GetPaginatedAsync(request);
    }

    public async Task<GenericResponse> RegisterAsync(Socio info, string token)
    {
        info.TokenCreate = token;
        info.Localidad = info.Localidad ?? info.Ciudad;
        await data.RegisterAsync(info);
        return new GenericResponse
        {
            Status = true,
            Message = "Socio registrado conéxito."
        };
    }

    public async Task<GenericResponse> UpdateAsync(Socio info, string token)
    {
        info.LastTokenUpdate = token;
        info.Localidad = info.Localidad ?? info.Ciudad;
        await data.UpdateAsync(info);
        return new GenericResponse
        {
            Status = true,
            Message = "Socio actualizado conéxito."
        };
    }

    public async Task<GenericResponse> ChangeRfcAsync(int id, CambiarRFCModel model, string token, (int, string) auth)
    {
        if (string.Compare(model.NuevoRfc, model.ConfirmarRfc, ignoreCase: true) != 0)
        {
            return new GenericResponse
            {
                Status = false,
                Message = "El nuevo R.F.C. no coincide en su confirmación, favor de validar."
            };
        }
        if (await (from e in data.GetAll()
                   where e.Rfc == model.NuevoRfc
                   select e).AnyAsync())
        {
            return new GenericResponse
            {
                Status = false,
                Message = "Ya se encuentra un socio con el R.F.C. " + model.NuevoRfc + "."
            };
        }
        Socio info = await (from e in data.GetAll()
                            where e.Rfc == model.Rfc
                            select e).FirstOrDefaultAsync();
        if (info == null)
        {
            return new GenericResponse
            {
                Status = false,
                Message = "No se encontró al socio con el R.F.C. " + model.Rfc + "."
            };
        }
        if (info.SocioId != id)
        {
            return new GenericResponse
            {
                Status = false,
                Message = "El socio con el R.F.C. " + model.Rfc + " no coincide con el Id especificado."
            };
        }
        info.LastTokenUpdate = token;
        info.Rfc = model.NuevoRfc;
        await data.UpdateAsync(info);
        return new GenericResponse
        {
            Status = true,
            Message = "R.F.C. de socio actualizado conéxito."
        };
    }

    public async Task<GenericResponse> SuspendAsync(int id, string token)
    {
        Socio saved = await data.GetAsync(id);
        saved.Estatus = Estatus.Inactiva;
        saved.LastTokenUpdate = token;
        saved.SuspendedOn = DateTime.Now;
        await data.UpdateAsync(saved);
        return new GenericResponse
        {
            Status = true,
            Message = "Socio suspendido conéxito."
        };
    }

    public async Task<GenericResponse> ActivateAsync(int id, string token)
    {
        Socio saved = await data.GetAsync(id);
        saved.Estatus = Estatus.Activa;
        saved.SuspendedOn = null;
        saved.LastTokenUpdate = token;
        await data.UpdateAsync(saved);
        return new GenericResponse
        {
            Status = true,
            Message = "Socio activado conéxito."
        };
    }

    public async Task<byte[]> Letter(int socioId, string basePath)
    {
        Socio socio = await data.GetAsync(socioId);
        GeneralesModel generales = JsonSerializer.Deserialize<GeneralesModel>((await sctData.ObtenerConfiguracionAsync("generales")).Data.RootElement.ToString(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        string filePath = Path.Combine(basePath, appSettings.LayoutsFolder.Base.Replace("~\\", ""), appSettings.LayoutsFolder.Documents.Folder, appSettings.LayoutsFolder.Documents.Letter.FileName);
        byte[] buffer = null;
        Dictionary<string, object> dicParameters = new Dictionary<string, object>
        {
            {
                "fecha",
                DateTime.Now
            },
            { "razonSocial", generales.RazonSocial }
        };
        using (DocumentElement document = new DocumentElement(XDocument.Load(filePath)))
        {
            buffer = document.Start(socio, dicParameters);
        }
        dicParameters.Clear();
        return buffer;
    }

    public async Task LoadLetter(int socioId, IFormFile file, string token, string basePath)
    {
        Socio socio = await data.GetAsync(socioId);
        DimensionFecha fecha = await sctData.ObtenerFechaAsync(DateTime.Today);
        var tarea = await data.Query<SocioTarea>().Where(e => e.SocioId == socio.SocioId && e.TipoTarea == TipoTareaSocio.EntregaCargaCartaCoordinado).FirstOrDefaultAsync();
        var fs = await Files.CreateTempFile(file, basePath, appSettings);
        var buffer = File.ReadAllBytes(fs.FullName);
        var jsonText = JsonSerializer.Serialize(new
        {
            FileName = fs.Name,
            Length = fs.Length,
            Extension = fs.Extension,
            Socio = socio.RazonSocial
        });
        var jsonDoc = JsonDocument.Parse(jsonText);
        if (tarea == null)
        {
            tarea = new SocioTarea
            {
                SocioId = socioId,
                TipoTarea = TipoTareaSocio.EntregaCargaCartaCoordinado,
                FechaRegistroId = fecha.DimensionFechaId,
                HoraRegistro = DateTime.Now.TimeOfDay,
                Token = token
            };
        }
        else
        {
            tarea.FechaActualizacionId = fecha.DimensionFechaId;
            tarea.HoraActualizacion = DateTime.Now.TimeOfDay;
            tarea.TokenActualizacion = token;
        }
        tarea.Documentos = buffer;
        tarea.Datos = jsonDoc;
        if (tarea.SocioTareaId > 0)
            await data.UpdateAsync(tarea,
                e => e.FechaActualizacionId,
                e => e.HoraActualizacion,
                e => e.TokenActualizacion,
                e => e.Documentos,
                e => e.Datos
                );
        else
            await data.RegisterAsync(tarea);
        await Task.CompletedTask;
    }

    public async Task<GenericResponse> GetManyAsync(int[] ids)
    {
        var lids = ids.ToList();
        Socio[] res = await (from e in data.GetAll()
                             where lids.Contains(e.SocioId)
                             select e).ToArrayAsync();
        return new GenericResponse<Socio[]>
        {
            Data = res,
            Status = true,
            Message = "Socios obtenidos"
        };
    }

    public async Task<GenericResponse<string>> LoadPartners(IFormFile file, string token, int authId, string basePath)
    {
        FileInfo fi = null;
        bool response = false;
        try
        {
            logger.LogInformation("Inicio de carga de socios");
            (FileInfo, string) tuple = await Files.InitFileFolder(file, basePath, appSettings.LayoutsFolder.LoadsImports.Folder, appSettings);
            fi = tuple.Item1;
            string rootPath = tuple.Item2;
            response = await GeneralUtils.LoadExcelDocument(fi, token, authId, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.LoadsImports.CATAL), data));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar datos de socio");
            throw ex;
        }
        finally
        {
            fi?.Delete();
        }
        return new GenericResponse<string>
        {
            Status = response
        };
    }

    public async Task<GenericResponse<Socio[]>> FindAsync(FindSocioModel request)
    {
        GenericResponse<Socio[]> res = new GenericResponse<Socio[]>();
        try
        {
            res.Status = true;
            IQueryable<Socio> q = data.GetAll();
            if (!string.IsNullOrWhiteSpace(request.Nombre))
            {
                q = q.Where((Socio x) => x.Nombre.ToLower().Contains(request.Nombre.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(request.APaterno))
            {
                q = q.Where((Socio x) => x.APaterno.ToLower().Contains(request.APaterno.ToLower()));
            }
            if (!string.IsNullOrWhiteSpace(request.AMaterno))
            {
                q = q.Where((Socio x) => x.AMaterno.ToLower().Contains(request.AMaterno.ToLower()));
            }
            if (request.TieneCamiones.HasValue)
            {
                if (request.TieneCamiones.Value)
                    q = q.Where(e => e.SociosCamiones.Any());
                else
                    q = q.Where(e => !e.SociosCamiones.Any());
            }
            GenericResponse<Socio[]> genericResponse = res;
            genericResponse.Data = await q.ToArrayAsync();
            genericResponse.Message = $"Se obtuvieron {genericResponse.Data.Count()} registros";
            return res;
        }
        catch (Exception ex2)
        {
            Exception ex = ex2;
            throw ex;
        }
    }

    public async Task<SocioTarea[]> GetTasks(int id)
    {
        return await data.Query<SocioTarea>().Where(e => e.SocioId == id).ToArrayAsync();
    }

    public async Task<byte[]> GetRFCsAsync(string webRootPath)
    {
        var listado = "";
        var rfcs = await data.Query<Socio>().Where(e => e.Estatus == Estatus.Activa).Select(e => e.Rfc).ToListAsync();
        if (rfcs.Count == 0)
            listado = "No hay RFC's registrados.";
        if (rfcs.Count == 1)
            listado = $"1|{rfcs.First()}";
        else
            listado = $"{rfcs.Count}|{rfcs.Aggregate((a, b) => $"{a}|{b}")}";
        return listado.GetBytes(); ;
    }
}
