using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using SCT.Common.Contracts;
using SCT.Common.Models;
using SCT.Common.Models.Settings;

namespace SCT.Common.Operaciones;

public class CalcularSaldoNotaCreditoOperation : IOperation<AgregarNotaCreditoModel>
{
    private readonly AgregarNotaCreditoModel model;
    private ContableModel contable;
    private ConfiguracionComprobanteModel configuracion;

    public CalcularSaldoNotaCreditoOperation(AgregarNotaCreditoModel model, ISCTData data)
    {
        this.model = model;

        Task.Run(async () =>
        {
            var response = await data.ObtenerConfiguracionAsync("contable");
            contable = JsonSerializer.Deserialize<ContableModel>(response.Data.RootElement.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            response = await data.ObtenerConfiguracionAsync("viaje_" + contable.VersionComprobante.Replace(".", "_"));
            configuracion = JsonSerializer.Deserialize<ConfiguracionComprobanteModel>(response.Data.RootElement.GetRawText(), new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }).Wait();
    }

    public async Task<AgregarNotaCreditoModel> ExecuteAsync(AgregarNotaCreditoModel model)
    {
        var subTotal = model.Detalle.Sum(e => e.Importe);
        var retenciones = 0M;
        var traslados = 0M;
        var total = 0M;

        model.ListaRetenciones = new System.Collections.Generic.List<ImpuestoModel>();
        model.ListaTraslados = new System.Collections.Generic.List<ImpuestoModel>();

        for (int i = 0; i < model.Detalle.Length; i++)
        {
            model.Detalle[i].ListaTraslados = new System.Collections.Generic.List<ImpuestoModel>();
            model.Detalle[i].ListaRetenciones = new System.Collections.Generic.List<ImpuestoModel>();
        }

        if (model.CalcularImpuestos)
        {
            foreach (var detalle in model.Detalle)
            {
                foreach (var traslado in configuracion.Traslados)
                {
                    detalle.ListaTraslados.Add(new ImpuestoModel
                    {
                        Base = detalle.Importe,
                        Importe = detalle.Importe * traslado.TasaOCuota,
                        TasaOCuota = traslado.TasaOCuota,
                        Impuesto = traslado.ClaveImpuesto,
                        TipoImpuesto = $"{traslado.Tipo}"
                    });
                }

                if (!model.ExcluirRetenciones)
                {
                    foreach (var retencion in configuracion.Retenciones)
                    {
                        detalle.ListaRetenciones.Add(new ImpuestoModel
                        {
                            Base = detalle.Importe,
                            Importe = detalle.Importe * retencion.TasaOCuota,
                            TasaOCuota = retencion.TasaOCuota,
                            Impuesto = retencion.ClaveImpuesto,
                            TipoImpuesto = $"{retencion.Tipo}"
                        });
                    }
                }
            }
        }

        foreach (var grupo in model.Detalle.SelectMany(e => e.ListaTraslados).GroupBy(e => new { e.Impuesto, e.TipoImpuesto, e.TasaOCuota }))
        {
            model.ListaTraslados.Add(new ImpuestoModel
            {
                Base = grupo.Sum(e=>e.Base),
                Importe = grupo.Sum(e=>e.Importe),
                Impuesto = grupo.Key.Impuesto,
                TasaOCuota = grupo.Key.TasaOCuota,
                TipoImpuesto = grupo.Key.TipoImpuesto
            });
        }

        foreach (var grupo in model.Detalle.SelectMany(e => e.ListaRetenciones).GroupBy(e => new { e.Impuesto, e.TipoImpuesto, e.TasaOCuota }))
        {
            model.ListaRetenciones.Add(new ImpuestoModel
            {
                Base = grupo.Sum(e => e.Base),
                Importe = grupo.Sum(e => e.Importe),
                Impuesto = grupo.Key.Impuesto,
                TasaOCuota = grupo.Key.TasaOCuota,
                TipoImpuesto = grupo.Key.TipoImpuesto
            });
        }

        traslados = model.ListaTraslados.Sum(e => e.Importe);
        retenciones = model.ListaRetenciones.Sum(e => e.Importe);

        total = subTotal + traslados - retenciones;

        model.SubTotal = subTotal;
        model.Retenciones = retenciones;
        model.Traslados = traslados;
        model.Total = total;

        return model;
    }

    public async Task<AgregarNotaCreditoModel> Execute()
    {
        return await ExecuteAsync(this.model);
    }
}
