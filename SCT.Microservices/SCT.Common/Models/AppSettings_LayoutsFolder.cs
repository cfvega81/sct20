namespace SCT.Common.Models;

public class AppSettings_LayoutsFolder
{
	public string Base { get; set; }

	public AppSettings_LayoutsFolder_FEImports FEImports { get; set; }

	public AppSettings_LayoutsFolder_PorteImports PorteImports { get; set; }

	public AppSettings_LayoutsFolder_Documents Documents { get; set; }

	public AppSettings_LayoutsFolder_LoadsImports LoadsImports { get; set; }
}
