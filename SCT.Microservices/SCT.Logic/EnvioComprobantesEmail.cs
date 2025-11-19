using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using SCT.Logic.Utils.Documents;
using SCT.Logic.Printers;

namespace SCT.Logic;

public class EnvioComprobantesEmail
{
	public class ComprobanteModelo
	{
		public Guid Uuid { get; set; }

		public string CorreoElectronico { get; set; }

		public string Atencion { get; set; }

		public int Id { get; set; }

		public Comprobante Comprobante { get; set; }

		public List<DocumentoModelo> Documentos { get; set; }

		public ComprobanteModelo()
		{
			Documentos = new List<DocumentoModelo>();
		}
	}
	public class DocumentoModelo
	{
		public string FileName { get; set; }

		public string ContentType { get; set; }

		public byte[] Buffer { get; set; }
	}
	private readonly string token;
	private readonly string basePath;
	private readonly AppSettings appSettings;
    private readonly AppSecureSettings secure;
	private readonly ISCTData data;
	private readonly IComprobanteLogic comprobanteLogic;

	public EnvioComprobantesEmail(string token, string basePath, AppSettings appSettings, AppSecureSettings secure, ISCTData data, IComprobanteLogic comprobanteLogic)
	{
		this.token = token;
		this.basePath = basePath;
		this.appSettings = appSettings;
        this.secure = secure;
		this.data = data;
		this.comprobanteLogic = comprobanteLogic;
	}
	private async Task<T> ObtenerConfiguracion<T>(string configuracion, string message)
	{
		Setting setting = await data.ObtenerConfiguracionAsync(configuracion);
		if (setting == null)
		{
			throw new Exception(message);
		}
		return ObtenerModelo<T>(setting);
	}
	private T ObtenerModelo<T>(Setting setting)
	{
		return JsonSerializer.Deserialize<T>(setting.Data.RootElement.GetRawText(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
	}
	private async Task<ComprobanteModelo[]> ObtenerComprobantes(Guid[] uuids)
	{
        var luuids = uuids.ToList();
		return (from e in await (from com in data.Query<Comprobante>()
				join via in data.Query<ComprobanteViaje>() on com.UUID equals via.UUID into viajes
				from _vi in viajes.DefaultIfEmpty()
				join cuo in data.Query<ComprobanteViaje>() on com.UUID equals cuo.UUID into cuotas
				from _cu in cuotas.DefaultIfEmpty()
				where luuids.Contains(com.UUID)
				select new ComprobanteModelo
				{
					Uuid = com.UUID,
					Id = ((_vi != null) ? _vi.ClienteId : _cu.SocioId),
					CorreoElectronico = ((_vi != null) ? _vi.Cliente.EMail : _cu.Socio.EMail),
					Atencion = ((_vi != null) ? _vi.Cliente.Atencion : _cu.Socio.RazonSocial)
				}).ToListAsync()
			group e by e.Uuid).SelectMany((IGrouping<Guid, ComprobanteModelo> e) => new ComprobanteModelo[1] { e.First() }).ToArray();
	}
	public async Task EnviarComprobantes(Guid[] uuids)
	{
		await ObtenerConfiguracion<GeneralesModel>("generales", "No existe configuración de datos generales.");
		EmailConfigModel emailConfig = await ObtenerConfiguracion<EmailConfigModel>("email_config", "No existe configuración de correo electrónico.");
		new ProcesadorDocumentoCFDI_PDF(comprobanteLogic, data, appSettings);
		ComprobanteModelo[] comprobantes = await ObtenerComprobantes(uuids);
		string[] ids = uuids.Select((Guid e) => e.ToString()).ToArray();
		await foreach ((string, Comprobante) item2 in comprobanteLogic.ObtenerCFDIs(ids))
		{
			string uuid = item2.Item1;
			Comprobante comprobante2 = item2.Item2;
			ComprobanteModelo cfdi = comprobantes.Where((ComprobanteModelo e) => e.Uuid.ToString() == uuid).First();
			cfdi.Comprobante = comprobante2;
			cfdi.Documentos.Add(new DocumentoModelo
			{
				Buffer = comprobante2.Cfdi,
				FileName = "cfdi_" + uuid.Replace("-", "_") + ".xml",
				ContentType = "text/xml"
			});
			byte[] cfdiPrinter = await comprobanteLogic.GenerateCFDIPrintDocument(comprobante2, basePath);
			cfdi.Documentos.Add(new DocumentoModelo
			{
				Buffer = cfdiPrinter,
				FileName = "cfdi_" + uuid.Replace("-", "_") + ".pdf",
				ContentType = "application/pdf"
			});
		}
        var dirDocument = Files.GetDocumentsFolder(appSettings, basePath);
        string filePath = Path.Combine(basePath, dirDocument.FullName, appSettings.LayoutsFolder.Documents.Cfdi.FileName);
		string xml2 = File.ReadAllText(filePath);
		List<string> cssContent = new List<string> { "<style>" };
		string[] styles = appSettings.LayoutsFolder.Documents.Cfdi.Styles ?? new string[] { };
		for (int i = 0; i < styles.Length; i++)
		{
			string cssPath = Path.Combine(path4: styles[i], path1: basePath, path2: appSettings.LayoutsFolder.Base.Replace("~\\", ""), path3: appSettings.LayoutsFolder.Documents.Folder);
			cssContent.Add(File.ReadAllText(cssPath));
		}
		cssContent.Add("</style>");
		string css = cssContent.Aggregate((string a, string b) => a + "\r" + b);
		xml2 = xml2.Replace("{{styles}}", css);
		foreach (IGrouping<int, ComprobanteModelo> comprobante in from e in comprobantes
			group e by e.Id)
		{
			ComprobanteModelo datos = comprobante.FirstOrDefault();
			MailMessage mail = new MailMessage
			{
				Sender = new MailAddress(emailConfig.User),
				From = new MailAddress(emailConfig.User),
				To = { datos.CorreoElectronico },
				Subject = "Comprobantes Fiscales por Internet",
				IsBodyHtml = true
			};
			foreach (ComprobanteModelo item in comprobante.Select((ComprobanteModelo e) => e))
			{
				foreach (DocumentoModelo doc in item.Documentos)
				{
					Attachment attachment = new Attachment(new MemoryStream(doc.Buffer), doc.FileName, doc.ContentType);
					mail.Attachments.Add(attachment);
				}
			}
			using DocumentElement docGen = new DocumentElement(XDocument.Parse(xml2));
			mail.Body = docGen.StartHtml(new
			{
				comprobante = datos,
				uuids = comprobante.Select((ComprobanteModelo e) => e.Uuid.ToString()).ToArray()
			}, new Dictionary<string, object>());
			Encryption encryption = new Encryption(appSettings, secure);
			using SmtpClient smtp = new SmtpClient(emailConfig.Server, emailConfig.Port);
			smtp.EnableSsl = emailConfig.Auth;
			smtp.Credentials = new NetworkCredential(emailConfig.User, encryption.Decrypt(emailConfig.Pass));
			await smtp.SendMailAsync(mail);
		}
	}
}
