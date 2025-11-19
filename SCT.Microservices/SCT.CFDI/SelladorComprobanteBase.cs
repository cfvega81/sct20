using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;

namespace SCT.CFDI;

public abstract class SelladorComprobanteBase: ISelladorComprobante
{
    protected Dictionary<string, string> dicNameSpaces = new Dictionary<string, string>();
    protected Func<AppSettings, string> CadenaOriginal;

    public abstract void Sellar(ComprobanteAbstract comprobante, KeyPassFEModel fe, AppSettings appSettings, AppSecureSettings secure, string basePath);


    public RSACryptoServiceProvider GetRSA(AppSettings appSettings, KeyPassFEModel keyPassFE, Encryption encryption)
	{
		PrivateKeyLocationEnum privateKeyLocation = appSettings.PrivateKeyLocation;
		RSACryptoServiceProvider result = privateKeyLocation switch
		{
			PrivateKeyLocationEnum.Key => encryption.GetKey(keyPassFE.KeyPath, encryption.Decrypt(keyPassFE.KeyPass)), 
			PrivateKeyLocationEnum.Store => encryption.GetStore(keyPassFE.PfxPath, encryption.Decrypt(keyPassFE.KeyPass)), 
			_ => null, 
		};
		return result;
	}

	public byte[] Transformar(byte[] me, string xslt)
	{
		using MemoryStream msIn = new MemoryStream(me);
		XsltArgumentList xsltArgs = new XsltArgumentList();
		XmlUrlResolver xmlResolver = new XmlUrlResolver();
		XPathDocument myXPathDoc = new XPathDocument(msIn);
		XslCompiledTransform myXslTrans = new XslCompiledTransform();
		XsltSettings settings = new XsltSettings(enableDocumentFunction: false, enableScript: true);
		myXslTrans.Load(xslt, settings, xmlResolver);
		using StringWriter str = new StringWriter();
		using (XmlTextWriter wri = new XmlTextWriter(str))
		{
			myXslTrans.Transform(myXPathDoc, xsltArgs, wri);
		}
		return str.ToString().GetBytes();
	}
}
