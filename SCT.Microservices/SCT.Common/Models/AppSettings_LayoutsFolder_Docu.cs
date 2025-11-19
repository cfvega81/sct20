namespace SCT.Common.Models;

public class AppSettings_LayoutsFolder_Documents
{
	public string Folder { get; set; }

	public AppSettings_LayoutsFolder_Document Letter { get; set; }

	public AppSettings_LayoutsFolder_Document Cfdi { get; set; }
}
public class AppSettings_LayoutsFolder_Document
{
	public string FileName { get; set; }

	public string[] Styles { get; set; }
}
