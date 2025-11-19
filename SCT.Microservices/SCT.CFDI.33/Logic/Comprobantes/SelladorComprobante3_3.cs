using SCT.CFDI.Models.v3_3;
using SCT.Common;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using SCT.Common.Utils;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SCT.CFDI._33.Logic.Comprobantes;

public class SelladorComprobante3_3 : SelladorComprobanteBase, ISelladorComprobante
{
    public string Version { get { return Constants.CFDI.VER_3_3.VER; } }
    
    public SelladorComprobante3_3()
	{
		dicNameSpaces = FENamespace3_3.Instancia.Namespaces;
        CadenaOriginal = appSettings => appSettings.Cfdi.v3_3.CadenaOriginal;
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
