namespace SCT.Common.Models;

public class AppSettings
{
	public string Algorithm { get; set; }
	public string ExpirationTime { get; set; }
	public byte ExpirationValue { get; set; }
	public string ExpirationUnit { get; set; }
	public byte RefreshValue { get; set; }
	public string RefreshUnit { get; set; }
	public string PublicPath { get; set; }
	public string PrivatePath { get; set; }
	public short AppPort { get; set; }
	public string TempFolder { get; set; }
	public string DataBackup { get; set; }
	public string CertificateFolder { get; set; }
	public string Logo { get; set; }
    public PrivateKeyLocationEnum PrivateKeyLocation { get; set; }
    public string BasePath { get; set; }
    public AppSettings_Cfdi Cfdi { get; set; }
	public AppSettings_LayoutsFolder LayoutsFolder { get; set; }
	public AppSettings_ReportsFolder ReportsFolder { get; set; }
}

public class AppSecureSettings
{
    public string Secret { get; set; }
    public string Key { get; set; }

}
