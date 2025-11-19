using System;
using System.IO;
using crypto = System.Security.Cryptography;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace SCT.RSA
{
    public class Encryption
    {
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
            crypto.RSA rsa = crypto.RSA.Create();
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
}
