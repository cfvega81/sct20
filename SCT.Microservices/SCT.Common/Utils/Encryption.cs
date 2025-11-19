using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SCT.Common.Models;

namespace SCT.Common.Utils;

public class Encryption
{
	private readonly AppSettings appSettings;
    private readonly AppSecureSettings secure;


    public Encryption(AppSettings _appSettings, AppSecureSettings appSecureSettings)
	{
		appSettings = _appSettings;
        this.secure = appSecureSettings;
	}

	public string Encrypt(string text)
	{
		byte[] buffer = Encoding.UTF8.GetBytes(text);
		using (X509Certificate2 x509 = new X509Certificate2(File.ReadAllBytes(appSettings.PublicPath)))
		{
			using RSA rsa = x509.GetRSAPublicKey();
			buffer = rsa.Encrypt(buffer, RSAEncryptionPadding.OaepSHA1);
		}
		return Convert.ToBase64String(buffer);
	}

	public string Decrypt(string text)
	{
		byte[] buffer = Convert.FromBase64String(text);
		using (X509Certificate2 x509 = new X509Certificate2(File.ReadAllBytes(appSettings.PrivatePath), secure.Key, X509KeyStorageFlags.MachineKeySet))
		{
			using RSA rsa = x509.GetRSAPrivateKey();
			buffer = rsa.Decrypt(buffer, RSAEncryptionPadding.OaepSHA1);
		}
		return Encoding.UTF8.GetString(buffer);
	}

	public (bool, string) Validate(string filePath, string password)
	{
		try
		{
			using X509Certificate2 x509 = new X509Certificate2(filePath, password);
			using (x509.GetRSAPrivateKey())
			{
				return (true, "ok");
			}
		}
		catch (Exception ex)
		{
			return (false, ex.Message);
		}
	}

	public bool Register(string filePath, string password)
	{
		try
		{
			X509Store store = new X509Store(StoreLocation.LocalMachine);
			store.Open(OpenFlags.ReadWrite);
			X509Certificate2 x509 = new X509Certificate2(filePath, password, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
			store.Add(x509);
			store.Close();
			return true;
		}
		catch (Exception)
		{
			throw;
		}
	}

	public X509Certificate2 Get(string filename)
	{
		return new X509Certificate2(filename);
	}

	public RSACryptoServiceProvider GetKey(string filename, string password)
	{
		RSA rsa = RSA.Create();
		byte[] buffer = File.ReadAllBytes(filename);
		rsa.ImportEncryptedPkcs8PrivateKey(password.GetBytes(), buffer, out var _);
		RSACryptoServiceProvider rsaCrypto = new RSACryptoServiceProvider();
		rsaCrypto.FromXmlString(rsa.ToXmlString(includePrivateParameters: true));
		return rsaCrypto;
	}

	public RSACryptoServiceProvider GetStore(string filename, string password)
	{
		X509Certificate2 publicCert = new X509Certificate2(filename, password, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);
		X509Store store = new X509Store(StoreLocation.LocalMachine);
		store.Open(OpenFlags.ReadOnly);
		X509Certificate2Enumerator enumerator = store.Certificates.GetEnumerator();
		while (enumerator.MoveNext())
		{
			X509Certificate2 c = enumerator.Current;
			if (c.GetCertHashString() == publicCert.GetCertHashString())
			{
				RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
				rsa.FromXmlString(c.PrivateKey.ToXmlString(includePrivateParameters: true));
				return rsa;
			}
		}
		throw new Exception("No se pudo recuperar la llave privada del Store");
	}
}
