using System.Text.Json;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Models.Operations;
using SCT.Common.Models.Settings;

namespace SCT.Common.Operaciones;

public class CalcularSaldoViajeOperation : IOperation<CalcularContrareciboViajeModel>
{
	private CalcularContrareciboViajeModel model;
	private ISCTData data;

	public CalcularSaldoViajeOperation(CalcularContrareciboViajeModel model, ISCTData data)
	{
		this.model = model;
		this.data = data;
	}

    public CalcularSaldoViajeOperation(ISCTData data)
    {
        this.data = data;
    }

    public async Task<CalcularContrareciboViajeModel> Execute()
	{
		ContableModel contable = JsonSerializer.Deserialize<ContableModel>((await data.ObtenerConfiguracionAsync("contable")).Data.RootElement.GetRawText(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
		ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("viaje_" + contable.VersionComprobante.Replace(".", "_"))).Data.RootElement.GetRawText(), new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});
        if (model.CalcularRetencion)
        {
            foreach (ConfiguracionComprobanteImpuesto retencion in configuracion.Retenciones)
            {
                model.Retenciones.Add(new ImpuestoModel
                {
                    Impuesto = retencion.ClaveImpuesto,
                    TasaOCuota = retencion.TasaOCuota,
                    TipoImpuesto = Constants.TipoImpuesto.RETENCION
                });
                model.ImpuestosRetenidos += (model.SubTotal * retencion.TasaOCuota);
            }
        }
		foreach (ConfiguracionComprobanteImpuesto traslado in configuracion.Traslados)
		{
			model.Traslados.Add(new ImpuestoModel
            {
                Impuesto = traslado.ClaveImpuesto,
                TasaOCuota = traslado.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO
            });
			model.ImpuestosTrasladados += model.SubTotal * traslado.TasaOCuota;
		}
		model.Total = model.SubTotal - model.ImpuestosRetenidos + model.ImpuestosTrasladados;
		return model;
	}

    public async Task<CalcularContrareciboViajeModel> ExecuteAsync(CalcularContrareciboViajeModel value)
    {
        ContableModel contable = JsonSerializer.Deserialize<ContableModel>((await data.ObtenerConfiguracionAsync("contable")).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        ConfiguracionComprobanteModel configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>((await data.ObtenerConfiguracionAsync("viaje_" + contable.VersionComprobante.Replace(".", "_"))).Data.RootElement.GetRawText(), new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        if (value.CalcularRetencion)
        {
            foreach (ConfiguracionComprobanteImpuesto retencion in configuracion.Retenciones)
            {
                value.Retenciones.Add(new ImpuestoModel
                {
                    Impuesto = retencion.ClaveImpuesto,
                    TasaOCuota = retencion.TasaOCuota,
                    TipoImpuesto = Constants.TipoImpuesto.RETENCION
                });
                value.ImpuestosRetenidos += (value.SubTotal * retencion.TasaOCuota);
            }
        }
        foreach (ConfiguracionComprobanteImpuesto traslado in configuracion.Traslados)
        {
            value.Traslados.Add(new ImpuestoModel
            {
                Impuesto = traslado.ClaveImpuesto,
                TasaOCuota = traslado.TasaOCuota,
                TipoImpuesto = Constants.TipoImpuesto.TRASLADO
            });
            value.ImpuestosTrasladados += value.SubTotal * traslado.TasaOCuota;
        }
        value.Total = value.SubTotal - value.ImpuestosRetenidos + value.ImpuestosTrasladados;
        return value;
    }
}
