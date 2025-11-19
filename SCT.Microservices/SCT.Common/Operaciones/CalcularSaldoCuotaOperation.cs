using System.Text.Json;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Models.Operations;
using SCT.Common.Models.Settings;

namespace SCT.Common.Operaciones;

public class CalcularSaldoCuotaOperation : IOperation<CalcularContrareciboViajeModel>
{
    private CalcularContrareciboViajeModel model;
    System.Func<string, Task<Entities.Setting>> obtenerConfiguracion;

    public CalcularSaldoCuotaOperation(CalcularContrareciboViajeModel model, ISCTData sctData)
    {
        this.model = model;
        obtenerConfiguracion = sctData.ObtenerConfiguracionAsync;
    }

    public async Task<CalcularContrareciboViajeModel> Execute()
    {
        ContableModel contable = JsonSerializer.Deserialize<ContableModel>((await obtenerConfiguracion("contable")).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await obtenerConfiguracion("cuota_" + contable.VersionComprobante.Replace(".", "_"))).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        decimal importe = model.SubTotal - model.Descuento;
        foreach (ConfiguracionComprobanteImpuesto retencion in configuracion.Retenciones)
        {
            var monto = retencion.Tipo == TipoImpuesto.Tasa ? importe * retencion.TasaOCuota : retencion.TasaOCuota;
            model.Retenciones.Add(new ImpuestoModel
            {
                Impuesto = retencion.ClaveImpuesto,
                TipoImpuesto = Constants.TipoImpuesto.RETENCION,
                TasaOCuota = retencion.TasaOCuota
            });
            model.ImpuestosRetenidos += monto;
        }
        foreach (ConfiguracionComprobanteImpuesto traslado in configuracion.Traslados)
        {
            var monto = traslado.Tipo == TipoImpuesto.Tasa ? importe * traslado.TasaOCuota : traslado.TasaOCuota;
            model.Traslados.Add(new ImpuestoModel
            {
                Impuesto = traslado.ClaveImpuesto,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO,
                TasaOCuota = traslado.TasaOCuota
            });
            model.ImpuestosTrasladados += monto;
        }
        model.Total = model.SubTotal - model.Descuento - model.ImpuestosRetenidos + model.ImpuestosTrasladados;
        return model;
    }

    public async Task<CalcularContrareciboViajeModel> ExecuteAsync(CalcularContrareciboViajeModel value)
    {
        ContableModel contable = JsonSerializer.Deserialize<ContableModel>((await obtenerConfiguracion("contable")).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await obtenerConfiguracion("cuota_" + contable.VersionComprobante.Replace(".", "_"))).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        decimal importe = value.SubTotal - value.Descuento;
        foreach (ConfiguracionComprobanteImpuesto retencion in configuracion.Retenciones)
        {
            var monto = retencion.Tipo == TipoImpuesto.Tasa ? importe * retencion.TasaOCuota : retencion.TasaOCuota;
            value.Retenciones.Add(new ImpuestoModel
            {
                Impuesto = retencion.ClaveImpuesto,
                TipoImpuesto = Constants.TipoImpuesto.RETENCION,
                TasaOCuota = retencion.TasaOCuota
            });
            value.ImpuestosRetenidos += monto;
        }
        foreach (ConfiguracionComprobanteImpuesto traslado in configuracion.Traslados)
        {
            var monto = traslado.Tipo == TipoImpuesto.Tasa ? importe * traslado.TasaOCuota : traslado.TasaOCuota;
            value.Traslados.Add(new ImpuestoModel
            {
                Impuesto = traslado.ClaveImpuesto,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO,
                TasaOCuota = traslado.TasaOCuota
            });
            value.ImpuestosTrasladados += monto;
        }
        value.Total = value.SubTotal - value.Descuento - value.ImpuestosRetenidos + value.ImpuestosTrasladados;
        return value;
    }
}
