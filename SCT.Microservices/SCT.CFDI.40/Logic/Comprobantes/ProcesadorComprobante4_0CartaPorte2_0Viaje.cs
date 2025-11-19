using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Settings;
using System;
using System.Collections.Generic;

namespace SCT.CFDI._40.Logic.Comprobantes
{
    public class ProcesadorComprobante4_0CartaPorte2_0Viaje : IProcesadorComprobanteCartaPorte
    {
        private readonly ISCTData data;
        SCT.Common.Collections.ProductosServicios productos;
        SCT.Common.Collections.Municipios municipios;

        public string Version => "4.0";
        public string VersionCartaPorte => "2.0";
        public TipoGeneracionCartaPorte TipoGeneracion => TipoGeneracionCartaPorte.ConViaje;

        public TipoCardinalidadCartaPorte Cardinalidad => TipoCardinalidadCartaPorte.Simple;
                
        public ProcesadorComprobante4_0CartaPorte2_0Viaje(ISCTData data)
        {
            productos = new Common.Collections.ProductosServicios(data);
            municipios = new Common.Collections.Municipios(data);
            this.data = data;
        }

        public IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarCartaPorteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            throw new InvalidOperationException("La generación de Carta Porte 2.0 ya no esta soportada desde el 31 de marzo del 2024.");
        }
    }

    public class ProcesadorComprobante4_0CartaPorte2_0Viaje_Multi : IProcesadorComprobanteCartaPorte
    {
        private readonly ISCTData data;
        SCT.Common.Collections.ProductosServicios productos;
        SCT.Common.Collections.Municipios municipios;

        public string Version => "4.0";
        public string VersionCartaPorte => "2.0";
        public TipoGeneracionCartaPorte TipoGeneracion => TipoGeneracionCartaPorte.ConViaje;

        public TipoCardinalidadCartaPorte Cardinalidad => TipoCardinalidadCartaPorte.Multiple;

        public ProcesadorComprobante4_0CartaPorte2_0Viaje_Multi(ISCTData data)
        {
            productos = new Common.Collections.ProductosServicios(data);
            municipios = new Common.Collections.Municipios(data);
            this.data = data;
        }

        public IAsyncEnumerable<(ComprobanteAbstract, DateTime, DimensionFecha, FolioDetalle)> Generar(GenerarCartaPorteModel model, ContableModel contable, GeneralesModel generales, string token)
        {
            throw new InvalidOperationException("La generación de Carta Porte 2.0 ya no esta soportada desde el 31 de marzo del 2024.");
        }
    }
}
