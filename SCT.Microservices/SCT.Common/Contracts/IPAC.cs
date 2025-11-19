using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SCT.Common.Models.CFDI;

namespace SCT.Common.Contracts;

public interface IPAC : IDisposable
{
	IAsyncEnumerable<ResultadoTimbrado> Timbrar(ComprobanteAbstract comprobante, Dictionary<string, string> dicNamespaces);
    Task<ResultadoCancelacion> Cancelar(string uuid, string rfc, string motivoCancelacion, string uuidSustitucion = "");
    Task<ResultadoCancelacion> Cancelar(Guid uuid, string rfc, string motivoCancelacion, string uuidSustitucion = "");
    Task<ResultadoEstatusCancelacion> GetStatus(string uuid);
    Task<byte[]> GenerarRepresentacionImpresa(string uuid);
}
