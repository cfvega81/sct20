using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using SCT.Logic.Utils;
using SCT.Logic.Utils.Imports;

namespace SCT.Logic;

public class FELogic : IFELogic
{
	private readonly IFEData data;

	private readonly AppSettings appSettings;
    private readonly AppSecureSettings secure;

    private readonly ISettingLogic settingLogic;

	private readonly ILogger<FELogic> logger;

	public FELogic(ILogger<FELogic> logger, IFEData data, AppSettings appSettings, AppSecureSettings secure, ISettingLogic settingLogic)
	{
		this.logger = logger;
		this.data = data;
		this.appSettings = appSettings;
		this.settingLogic = settingLogic;
        this.secure = secure;
	}

	public async Task<bool> LoadGeneralCatalogs(IFormFile file, string ver, string token, string basePath)
	{
		FileInfo fi = null;
		bool response = false;
		try
		{
			string layoutFolder = appSettings.LayoutsFolder.FEImports.Folder + "\\v" + ver.Replace(".", "");
			(FileInfo, string) tuple = await Files.InitFileFolder(file, basePath, layoutFolder, appSettings);
			fi = tuple.Item1;
			string rootPath = tuple.Item2;
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.COP), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.FDP), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.IMP), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.MDP), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.MON), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.PAI), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.REF), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.TAC), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.TIC), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.TIF), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.TIR), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.UNI), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.FEImports.USC), data));
			return response;
		}
		catch (Exception ex)
		{
            logger.LogError(ex, "Error al cargar catalogos generales.");
            throw;
        }
        finally
		{
			fi?.Delete();
		}
	}

	public async Task<bool> LoadProductsCatalog(IFormFile file, string ver, string token, string basePath)
	{
		FileInfo fi = null;
		bool response = false;
		try
		{
			string layoutFolder = appSettings.LayoutsFolder.FEImports.Folder + "\\v" + ver.Replace(".", "");
			(FileInfo, string) tuple = await Files.InitFileFolder(file, basePath, layoutFolder, appSettings);
			fi = tuple.Item1;
			response = await GeneralUtils.LoadExcelDocument(layoutImport: new LayoutImport(Path.Combine(tuple.Item2, appSettings.LayoutsFolder.FEImports.PRO), data), file: fi, token: token, authId: -1);
			return response;
		}
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar catalogos de productos.");
            throw;
		}
		finally
		{
			fi?.Delete();
		}
	}

	public async Task<bool> LoadPorteCatalogs(IFormFile file, string ver, string token, string basePath)
	{
		FileInfo fi = null;
		bool response = false;
		try
		{
			string layoutFolder = appSettings.LayoutsFolder.PorteImports.Folder + "\\v" + ver.Replace(".", "_");
			(FileInfo, string) tuple = await Files.InitFileFolder(file, basePath, layoutFolder, appSettings);
			fi = tuple.Item1;
			string rootPath = tuple.Item2;
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.AUTO), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.CIUD), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.COLO), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.EMBA), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.LOCA), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.PERM), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.PESO), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.REMO), data));
			response = await GeneralUtils.LoadExcelDocument(fi, token, -1, new LayoutImport(Path.Combine(rootPath, appSettings.LayoutsFolder.PorteImports.TRAN), data));
			return response;
		}
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar catalogos de carta porte.");
            return response;
		}
		finally
		{
			fi?.Delete();
		}
	}

	public async Task<bool> LoadPorteProductsCatalog(IFormFile file, string ver, string token, string basePath)
	{
		FileInfo fi = null;
		bool response = false;
		try
		{
			string layoutFolder = appSettings.LayoutsFolder.PorteImports.Folder + "\\v" + ver.Replace(".", "_");
			(FileInfo, string) tuple = await Files.InitFileFolder(file, basePath, layoutFolder, appSettings);
			fi = tuple.Item1;
			response = await GeneralUtils.LoadExcelDocument(layoutImport: new LayoutImport(Path.Combine(tuple.Item2, appSettings.LayoutsFolder.PorteImports.PROD), data), file: fi, token: token, authId: -1);
			return response;
		}
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar catalogos de productos de carta porte.");
            return response;
		}
		finally
		{
			fi?.Delete();
		}
	}

	public async Task<PaginatedResponse<JsonDocument>> GetPaginatedAsync<TEntity>(string type, string ver, string stype, PaginatedRequest request) where TEntity : class
	{
		return await data.GetPaginatedAsync<TEntity>(type, ver, stype, request);
	}

	public async Task<dynamic> GetAsync(string type, string ver, string stype, string code)
	{
		return await (from e in data.Query<FECatalog>()
			where e.Type == type && e.Ver == ver && e.SType == stype && e.Data.RootElement.GetProperty("code").GetString() == code
			select e).FirstOrDefaultAsync();
	}

	public async Task<dynamic> GetAllAsync(string type, string ver, string stype, string prop, string code)
	{
		IQueryable<FECatalog> q = from e in data.Query<FECatalog>()
			where e.Type == type && e.Ver == ver && e.SType == stype
			select e;
		if (!string.IsNullOrWhiteSpace(prop))
		{
			q = q.Where((FECatalog e) => e.Data.RootElement.GetProperty(prop).GetString() == code);
		}
		return await q.ToListAsync();
	}

	public async Task<bool> LoadFileCer(IFormFile file, string token, (int, string) auth, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando certificado");
			FileInfo fs = await Files.SaveFile(file, webRootPath, appSettings.CertificateFolder);
			KeyPassFEModel setting = await GetSetting(token, auth.Item2, webRootPath);
			setting.CerPath = fs.FullName;
			await settingLogic.SaveAsync("key-pass-fe", token, setting);
			logger.LogInformation("Certificado guardado");
			return true;
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar certificado");
			throw ex;
		}
	}

	public async Task<bool> LoadFileKey(IFormFile file, string token, (int, string) auth, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando llave privada");
			FileInfo fs = await Files.SaveFile(file, webRootPath, appSettings.CertificateFolder);
			KeyPassFEModel setting = await GetSetting(token, auth.Item2, webRootPath);
			setting.KeyPath = fs.FullName;
			await settingLogic.SaveAsync("key-pass-fe", token, setting);
			logger.LogInformation("Llave privada guardada");
			return true;
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar llave privada");
			throw ex;
		}
	}

	public async Task<bool> LoadFilePfx(IFormFile file, string token, (int, string) auth, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando certificado de intercambio");
			FileInfo fs = await Files.SaveFile(file, webRootPath, appSettings.CertificateFolder);
			KeyPassFEModel setting = await GetSetting(token, auth.Item2, webRootPath);
			setting.PfxPath = fs.FullName;
			await settingLogic.SaveAsync("key-pass-fe", token, setting);
			logger.LogInformation("Certificado de intercambio guardado");
			return true;
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar certificado de intercambio");
			throw ex;
		}
	}

	public async Task<GenericResponse> ChangeKeyPassword(SetPasswordRequest request, string token, (int, string) auth, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando clave de llave privada");
			if (request.NewPass != request.ValPass)
			{
				return new GenericResponse
				{
					Message = "Las claves no coinciden",
					Status = false
				};
			}
			KeyPassFEModel setting = await GetSetting(token, auth.Item2, webRootPath);
			if (appSettings.PrivateKeyLocation == PrivateKeyLocationEnum.Key && string.IsNullOrWhiteSpace(setting.KeyPath))
			{
				return new GenericResponse
				{
					Message = "No se ha cargado la llave privada",
					Status = false
				};
			}
			if (appSettings.PrivateKeyLocation == PrivateKeyLocationEnum.Store && string.IsNullOrWhiteSpace(setting.PfxPath))
			{
				return new GenericResponse
				{
					Message = "No se ha cargado el cerficado de intercambio",
					Status = false
				};
			}
			Encryption encrypt = new Encryption(appSettings, secure);
			if (appSettings.PrivateKeyLocation == PrivateKeyLocationEnum.Key)
			{
				RSACryptoServiceProvider rsa = encrypt.GetKey(setting.KeyPath, request.NewPass);
				try
				{
				}
				finally
				{
					((IDisposable)(object)rsa)?.Dispose();
				}
			}
			if (appSettings.PrivateKeyLocation == PrivateKeyLocationEnum.Store)
			{
				encrypt.Register(setting.PfxPath, request.NewPass);
			}
			setting.KeyPass = encrypt.Encrypt(request.NewPass);
			await settingLogic.SaveAsync("key-pass-fe", token, setting);
			logger.LogInformation("Clave de llave privada guardada");
			return new GenericResponse
			{
				Message = "Clave guardad con éxito",
				Status = true
			};
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar la clave de la llave privada");
			throw;
		}
	}

	private async Task<KeyPassFEModel> GetSetting(string token, string tokenAuth, string webRootPath)
	{
		KeyPassFEModel setting = await settingLogic.ObtenerKeyPassFE(initialize: true, webRootPath);
		setting.Fecha = DateTime.Now;
		setting.Token = token;
		setting.TokenAuth = tokenAuth;
		return setting;
	}

	public async Task<GenericResponse> GuardarConfigComprobanteAsync(ConfiguracionComprobanteModel model, string token, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando configuración de comprobante");
			await settingLogic.SaveAsync(model.Tipo, token, model);
			logger.LogInformation("Configuración de comprobante guardado");
			return new GenericResponse
			{
				Message = "Configuración de comprobante guardado conéxito",
				Status = true
			};
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar la configuración de comprobante");
			throw;
		}
	}

	public async Task<GenericResponse> ObtenerConfigComprobante(string name)
	{
		try
		{
			logger.LogInformation("Obteniendo configuración de comprobante");
			GenericResponse configuracion = await settingLogic.GetAsync(name);
			logger.LogInformation("Configuración de comprobante obtenida");
			return configuracion;
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al obtener la configuración de comprobante");
			throw;
		}
	}

	public async Task<GenericResponse> ObtenerConfigFE()
	{
		try
		{
			logger.LogInformation("Obteniendo configuración de comprobante");
			GenericResponse configuracion = await settingLogic.GetAsync("key-pass-fe");
			logger.LogInformation("Configuración de comprobante obtenida");
			return configuracion;
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al obtener la configuración de comprobante");
			throw;
		}
	}

	public async Task<GenericResponse> GuardarConfigFEAsync(KeyPassFEModel model, string token, (int, string) auth, string webRootPath)
	{
		try
		{
			logger.LogInformation("Guardando configuración de facturación electrónica");
			KeyPassFEModel setting = await GetSetting(token, auth.Item2, webRootPath);
			setting.Ambiente = model.Ambiente;
			setting.Proveedor = model.Proveedor;
			setting.Pacs = model.Pacs;
			setting.Token = token;
			Encryption encrypt = new Encryption(appSettings, secure);
			KeyPassFEPACModel[] pacs = setting.Pacs;
			foreach (KeyPassFEPACModel pac in pacs)
			{
				if (pac.Pass.Length < 25)
				{
					pac.Pass = encrypt.Encrypt(pac.Pass);
				}
			}
			await settingLogic.SaveAsync("key-pass-fe", token, setting);
			logger.LogInformation("Configuración de comprobante guardado");
			return new GenericResponse
			{
				Message = "Configuración de facturación electrónica guardado conéxito",
				Status = true
			};
		}
		catch (Exception ex2)
		{
			Exception ex = ex2;
			logger.LogError(ex, "Error al guardar la configuración de facturación electrónica");
			throw;
		}
	}
}
