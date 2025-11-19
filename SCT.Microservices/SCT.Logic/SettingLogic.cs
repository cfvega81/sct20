using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using FastReport.Utils;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;

namespace SCT.Logic;

public class SettingLogic : ISettingLogic
{
    private readonly ISCTData data;
    private readonly AppSettings appSettings;
    private readonly AppSecureSettings secure;

    public SettingLogic(ISCTData data, AppSettings appSettings, AppSecureSettings secure)
	{
        this.data = data;
		this.appSettings = appSettings;
        this.secure = secure;
	}

	private Setting initSetting(string name, string basePath)
	{
		XDocument xDoc = XDocument.Load(appSettings.DataBackup.Replace("~", basePath));
		Func<XElement, IEnumerable<string>> getStringProperties = (XElement item) => from data in item.Elements()
			where data.Attribute("type")?.Value == "string"
			select $"\"{data.Name}\":\"{data.Value}\"";
		Func<XElement, IEnumerable<string>> getNonStringProperties = (XElement item) => from data in item.Elements()
			where data.Attribute("type") == null
			select $"\"{data.Name}\":{data.Value}";
		IEnumerable<XElement> xItems = from item in xDoc.Root.Elements("item")
			select (item);
		IEnumerable<string> xItem = from item in xItems
			where item.Attribute("key").Value == name
			select "{ " + getStringProperties(item).Union(getNonStringProperties(item)).Aggregate((string a, string b) => a + "," + b) + " }";
		string json = xItem.FirstOrDefault() ?? "{}";
		return new Setting
		{
			CreatedOn = DateTime.Now,
			Data = JsonDocument.Parse(json),
			Name = name
		};
	}

	public async Task<NCModel> ObtenerNC(bool initialize = false, string basePath = "")
    {
        string name = "nc";
        Setting setting = await data.ObtenerConfiguracionAsync(name);
        if (initialize)
        {
            setting = initSetting(name, basePath);
        }
        if (setting == null)
        {
            throw new Exception("No esta definida la configuración para notas de crédito.");
        }
        return JsonSerializer.Deserialize<NCModel>(setting.Data.RootElement.ToString(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }


    public async Task<ContableModel> ObtenerContable(bool initialize = false, string basePath = "")
	{
		string name = "contable";
		Setting setting = await data.ObtenerConfiguracionAsync(name);
		if (initialize)
		{
			setting = initSetting(name, basePath);
		}
		if (setting == null)
		{
			throw new Exception("No esta definida la configuración de impuestos y comisiones.");
		}
		var model = JsonSerializer.Deserialize<ContableModel>(setting.Data.RootElement.ToString(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});

        Constants.IMPORTE = model.Importe;
        Constants.IMPORTEMXN = model.ImporteMXN;

        return model;
	}

    public async Task<CancelationModel> ObtenerCancelation(string version, bool initialize = false, string basePath = "")
    {
        string vers = version.Replace(".", "_");
        string name = $"cancelation_{vers}";
        Setting setting = await data.ObtenerConfiguracionAsync(name);
        if (initialize)
        {
            setting = initSetting(name, basePath);
        }
        if (setting == null)
        {
            throw new Exception("No esta definida la configuración para los codigos de respuesta de cancelacion");
        }
        var model = JsonSerializer.Deserialize<CancelationModel>(setting.Data.RootElement.ToString(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return model;
    }

	public async Task<GeneralesModel> ObtenerGenerales(bool initialize = false, string basePath = "")
	{
		string name = "generales";
		Setting setting = await data.ObtenerConfiguracionAsync(name);
		if (initialize)
		{
			setting = initSetting(name, basePath);
		}
		if (setting == null)
		{
			throw new Exception("No esta definida la configuración de generales.");
		}
		return JsonSerializer.Deserialize<GeneralesModel>(setting.Data.RootElement.ToString(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
	}

	public async Task<KeyPassFEModel> ObtenerKeyPassFE(bool initialize = false, string basePath = "")
	{
		string name = "key-pass-fe";
		Setting setting = await data.ObtenerConfiguracionAsync(name);
		if (setting == null && initialize)
		{
			setting = initSetting(name, basePath);
		}
		if (setting == null)
		{
			throw new Exception("No esta definida la configuración de la clave de la llave privada.");
		}
		return JsonSerializer.Deserialize<KeyPassFEModel>(setting.Data.RootElement.ToString(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
	}

	public async Task<GenericResponse> GetOrInitAsync(string name, string token, string basePath)
	{
		Setting res = await data.ObtenerConfiguracionAsync(name);
		if (res == null)
		{
			res = initSetting(name, basePath);
			res.TokenCreate = token;
			await data.GuardarConfiguracionAsync(res);
		}
		return new GenericResponse<Setting>
		{
			Data = res,
			Message = "Configuración encontrada.",
			Status = true
		};
	}

	public async Task<GenericResponse> GetAsync(string name)
	{
		Setting res = await data.ObtenerConfiguracionAsync(name);
		return new GenericResponse<Setting>
		{
			Data = res,
			Message = res != null ? "Configuración encontrada" : $"No existe configuración {name}",
			Status = res != null
		};
	}

	public async Task<GenericResponse> UpdateAsync(string name, string token, dynamic model)
	{
		Setting res = await data.ObtenerConfiguracionAsync(name);
		res.LastTokenUpdate = token;
        await data.ActualizarConfiguracionAsync(res, model);
		return new GenericResponse
		{
			Message = "Configuración actualizada.",
			Status = true
		};
	}

	public async Task<GenericResponse> SaveAsync(string name, string token, dynamic model)
	{
		Setting setting = await data.ObtenerConfiguracionAsync(name);
		if (setting == null)
		{
			setting = new Setting
			{
				Name = name,
				Data = JsonDocument.Parse(JsonSerializer.Serialize(model)),
				CreatedOn = DateTime.Now,
				TokenCreate = token
			};
			await data.GuardarConfiguracionAsync(setting);
		}
		else
		{
			setting.LastTokenUpdate = token;
			await data.ActualizarConfiguracionAsync(setting, model);
		}
		return new GenericResponse
		{
			Message = "Configuración actualizada.",
			Status = true
		};
	}

	public async Task<GenericResponse> UpdateEmailAsync(string name, string token, (int, string) auth, EmailConfigModel model)
	{
		Setting setting2 = await data.ObtenerConfiguracionAsync(name);
		if (setting2 == null)
		{
			setting2 = new Setting
            {
                Name = name,
                Data = JsonDocument.Parse(JsonSerializer.Serialize(model)),
                CreatedOn = DateTime.Now,
                TokenCreate = token
			};
			await data.GuardarConfiguracionAsync(setting2);
		}
		else
		{
			setting2.LastTokenUpdate = token;
			EmailConfigModel dbData = JsonSerializer.Deserialize<EmailConfigModel>(setting2.Data.RootElement.GetRawText()) ?? new EmailConfigModel();
			dbData.Server = model.Server;
			dbData.Port = model.Port;
			dbData.User = model.User;
			dbData.Auth = model.Auth;
            dbData.IsGmail = model.IsGmail;
			if (model.SetPass)
			{
				Encryption encription = new Encryption(appSettings, secure);
				dbData.Pass = encription.Encrypt(model.Pass);
			}
            if (model.SetToken)
            {
                Encryption encription = new Encryption(appSettings, secure);
                dbData.Token = encription.Encrypt(model.Token);
            }
            await data.ActualizarConfiguracionAsync(setting2, dbData);
		}
		return new GenericResponse
		{
			Message = "Configuración actualizada.",
			Status = true
		};
	}
}
