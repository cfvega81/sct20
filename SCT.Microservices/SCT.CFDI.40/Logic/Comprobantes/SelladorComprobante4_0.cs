using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.CFDI.Models.v4_0;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SCT.CFDI._40.Logic.Comprobantes;

public class SelladorComprobante4_0 : SelladorComprobanteBase
{
    public string Version { get { return Constants.CFDI.VER_4_0.VER; } }
    
    public SelladorComprobante4_0()
	{
		dicNameSpaces = FENamespace4_0.Instancia.Namespaces;
        CadenaOriginal = appSettings => appSettings.Cfdi.v4_0.CadenaOriginal;
    }

    public override void Sellar(ComprobanteAbstract comprobante, KeyPassFEModel fe, AppSettings appSettings, AppSecureSettings secure, string basePath)
    {
        RSACryptoServiceProvider rsa = null;
        try
        {
            string cadenaOriginalPath = CadenaOriginal(appSettings).Replace("~", basePath);
            Encryption encription = new Encryption(appSettings, secure);
            string pass = encription.Decrypt(fe.KeyPass);
            using X509Certificate2 cert = encription.Get(fe.CerPath);
            string ress = (comprobante.NoCertificado = (from x in Encoding.Default.GetString(cert.GetSerialNumber()).Reverse()
                                                        select x.ToString()).Aggregate((string a, string b) => a + b));
            byte[] buffer = comprobante.CFDIToXml(dicNameSpaces);
            string xml = buffer.GetString();

            var SAVE_CFDI_XML = Environment.GetEnvironmentVariable("SAVE_CFDI_XML");

            if (SAVE_CFDI_XML != null && SAVE_CFDI_XML.ToLower() == "y")
            {
                var path = "c:\\xmls\\";
                if (!System.IO.Directory.Exists(path))
                {
                    System.IO.Directory.CreateDirectory(path);
                }
                System.IO.File.WriteAllText(System.IO.Path.Combine(path, $"cfdi_{comprobante.Folio}{comprobante.Serie}.xml"), xml);
            }
            
            string cadenaOriginal = Transformar(buffer, cadenaOriginalPath).GetString();
            rsa = GetRSA(appSettings, fe, encription);
            comprobante.Sello = rsa.SignData(cadenaOriginal.GetBytes(), CryptoConfig.MapNameToOID("SHA256")).ToBase64();
            comprobante.Certificado = cert.GetRawCertData().ToBase64();
        }
        finally
        {
            rsa?.Dispose();
        }
    }
}
