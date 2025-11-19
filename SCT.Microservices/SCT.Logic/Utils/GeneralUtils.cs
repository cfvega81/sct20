using System.IO;
using System.Threading.Tasks;
using OfficeOpenXml;
using SCT.Logic.Utils.Imports;

namespace SCT.Logic.Utils;

public class GeneralUtils
{
	public static void SetLicencesOffice()
	{
		ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
	}

	public static async Task<bool> LoadExcelDocument(FileInfo file, string token, int authId, BaseLayoutImport layoutImport)
	{
		SetLicencesOffice();
		layoutImport.SetParameter("token", token);
        if (authId > 0)
        {
            layoutImport.SetParameter("token-auth", authId);
        }
		using (ExcelPackage package = new ExcelPackage(file))
		{
			await layoutImport.ProcessData(package);
		}
		return true;
	}
}
