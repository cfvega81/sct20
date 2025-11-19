using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using SCT.Common.Models;

namespace SCT.Common.Utils;

public class Files
{
	public static async Task<FileInfo> CreateTempFile(IFormFile file, string basePath, AppSettings appSettings)
	{
		string folderPath = appSettings.TempFolder.Replace("~", basePath);
		var dir = Directory.CreateDirectory(folderPath);
		string fullpath = Path.Combine(dir.FullName, file.FileName);
		FileInfo fs = new FileInfo(fullpath);
		using (FileStream s = fs.OpenWrite())
		{
			await file.CopyToAsync(s);
		}
		return fs;
	}

	public static async Task<(FileInfo, string)> InitFileFolder(IFormFile file, string basePath, string folder, AppSettings appSettings)
	{
		FileInfo fi = await CreateTempFile(file, basePath, appSettings);
		string rootPath = Path.Combine(appSettings.LayoutsFolder.Base.Replace("~", basePath), folder);
		return (fi, rootPath);
	}

	public static async Task<FileInfo> SaveFile(IFormFile file, string basePath, string folder)
	{
		string folderPath = folder.Replace("~", basePath);
		Directory.CreateDirectory(folderPath);
		string fullpath = Path.Combine(folderPath, file.FileName);
		FileInfo fi = new FileInfo(fullpath);
		using (FileStream s = fi.OpenWrite())
		{
			await file.CopyToAsync(s);
		}
		return fi;
	}

    public static DirectoryInfo GetLayoutsFolder(AppSettings appSettings, string baseFolder)
    {
        return Directory.CreateDirectory(appSettings.LayoutsFolder.Base.Replace("~\\", baseFolder));
    }
    public static DirectoryInfo GetDocumentsFolder(AppSettings appSettings, string baseFolder)
    {
        return Directory.CreateDirectory($"{appSettings.LayoutsFolder.Base.Replace("~\\", baseFolder)}\\{appSettings.LayoutsFolder.Documents.Folder}");
    }
    public static DirectoryInfo GetReportsFolder(AppSettings appSettings, string baseFolder)
    {
        return Directory.CreateDirectory($"{appSettings.ReportsFolder.Base.Replace("~\\", baseFolder)}");
    }
    public static DirectoryInfo GetTempFolder(AppSettings appSettings, string folder, string baseFolder)
    {
        return Directory.CreateDirectory($"{appSettings.TempFolder.Replace("~\\", baseFolder)}\\{folder}");
    }
}
