using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0CartaPorte3_1Viaje_Multi : IProcesadorComprobanteCartaPorte
    {
        private readonly ISCTData data;
        SCT.Common.Collections.ProductosServicios productos;
        SCT.Common.Collections.Municipios municipios;

        public string Version => "4.0";
        public string VersionCartaPorte => "3.1";
        public TipoGeneracionCartaPorte TipoGeneracion => TipoGeneracionCartaPorte.ConViaje;
        public TipoCardinalidadCartaPorte Cardinalidad => TipoCardinalidadCartaPorte.Multiple;

        public ProcesadorComprobante4_0CartaPorte3_1Viaje_Multi(ISCTData data)
        {
            productos = new Common.Collections.ProductosServicios(data);
            municipios = new Common.Collections.Municipios(data);
            this.data = data;
        }

        public async IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarCartaPorteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            var procesador = new ProcesadorComprobante4_0CartaPorte3_1Viaje(data);

            foreach (var viaje in model.Viajes)
            {
                var childModel = new GenerarCartaPorteModel
                {
                    CalcularRetencion = model.CalcularRetencion,
                    Cardinalidad = model.Cardinalidad,
                    ClienteId = model.ClienteId,
                    DatosCartaPorte =  model.DatosCartaPorte,
                    DatosComprobante = model.DatosComprobante,
                    PrecioPorUnidad = model.PrecioPorUnidad,    
                    TipoGeneracion = model.TipoGeneracion,
                    Viajes = new[] { viaje }
                };
                childModel.DatosCartaPorte.Mercancias[0].Cantidad = viaje.Mercancias.Cantidad;
                childModel.DatosCartaPorte.Mercancias[0].PesoKG = viaje.Mercancias.PesoKG;
                childModel.DatosCartaPorte.Autotransporte = viaje.Autotransporte;
                childModel.DatosCartaPorte.FigurasTransporte = viaje.FigurasTransporte;

                await foreach (var procesado in procesador.Generar(childModel, contable, generales, token))
                {
                    yield return procesado;
                }
            }

            yield return (null, DateTime.MinValue, null, null);
        }
    }

}
