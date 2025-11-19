using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System.Threading.Tasks;

namespace SCT.Common.Contracts;

public interface ISelladorComprobante
{
    void Sellar(ComprobanteAbstract comprobante, KeyPassFEModel fe, AppSettings appSettings, AppSecureSettings secure, string basePath);

}
