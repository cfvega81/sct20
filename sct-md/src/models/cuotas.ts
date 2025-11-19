import { PLATFORM } from "aurelia-framework";
import { AureliaGridInstance, Column, Formatter, Formatters, GridOption } from "aurelia-slickgrid";
import { DatosComprobante } from "./comprobantes";
PLATFORM.moduleName("./comprobantes");

export class CuotaPorCancelarModel {
   static map(obj: any): CuotaPorCancelarModel {
      let toReturn = new CuotaPorCancelarModel();
      for (const prop in obj) {
         if (Object.prototype.hasOwnProperty.call(obj, prop)) {
            toReturn[prop] = obj[prop];
         }
      }
      return toReturn;
   }

   cuotaId: number;
   motivo: string;
}

export class PagarCuotaRequest {
   cuotas: CuotaPorPagarModel[];
   facturable: boolean;
   datosComprobante: DatosComprobante;

   moneda: string;
   formaPago: string;
   metodoPago: string;
   usoCFDI: string;
}

export class CuotaPorPagarModel {

   static map(obj: any): CuotaPorPagarModel {
      let toReturn = new CuotaPorPagarModel();
      for (const prop in obj) {
         if (Object.prototype.hasOwnProperty.call(obj, prop)) {
            toReturn[prop] = obj[prop];
         }
      }
      return toReturn;
   }

   cuotaId: number;
   numero: string;
   concepto: string;
   fecha: Date;
   importe: number;
   pagado: number;
   porPagar: number;
   descuento: number;
   fechaId: number;
   permisoId: number;
   socioId: number;
}

export class GenerarCuotaModel {
   audiencia: CuotaAudiencia;
   cardinalidad: CuotaCardinalidad;
   seleccion: CuotaSeleccion;
   dimension: CuotaDimension;
   ids: number[];
   concepto: string;
   importe: number;
   tipo: CuotaTipo;
   periodo: CuotaPeriodo;
   fechaInicial: Date;
   fechaFinal: Date;
   items: string[];
}

export enum CuotaAudiencia {
   Socios = 1,
   Concesiones = 2
}

export enum CuotaCardinalidad {
   Un_Socio = 1,
   Muchos_Socios = 2
}

export enum CuotaSeleccion {
   Seleccion = 1,
   Todos = 2
}

export enum CuotaTipo {
   Ordinaria = 1,
   Castigo = 2,
   Manejo_Cuenta = 3,
   Nuevo_Ingreso = 4,
   Extraordinaria = 5
}

export enum CuotaPeriodo {
   Unico = 1,
   Rango_Fechas = 2
}

export enum CuotaDimension {
   Por_Socio = 1,
   Por_Concesion = 2
}

export class Caja {
   concepto: string = '';
   importe: number = 0;
   tipo: TipoMovimientoCaja;
}

export enum TipoMovimientoCaja {
   Entrada = 1,
   Salida = 0
}

export class SociosAlianzaGrid {
   options: GridOption;
   columnDefinitions: Column[];
   aureliaGrid!: AureliaGridInstance;

   constructor(container: string) {
      const self = this;
      this.columnDefinitions = [
         { id: 'socio', name: 'Socio', field: 'NombreCompleto', sortable: true, minWidth: 100 },
         { id: 'cantidad', name: 'Cantidad', field: 'Cantidad', sortable: true, minWidth: 100, maxWidth: 100 }
      ];
      this.options = {
         datasetIdPropertyName: "SocioId",
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         enableFiltering: true,
         multiColumnSort: false,
         autoResize: {
            container: `#${container}`,
            maxHeight: 500
         },
         rowSelectionOptions: {
            selectActiveRow: true
         }
      };
   }

   treeFormatter: Formatter = (row, cell, value, columDef, dataContext, grid) => {
      return value;
   };
}

export class CuotasAlianzaGrid {
   options: GridOption;
   columnDefinitions: Column[];
   aureliaGrid!: AureliaGridInstance;

   constructor(container: string) {
      const self = this;
      this.columnDefinitions = [
         { id: 'Concepto', name: 'Concepto', field: 'Concepto', sortable: true, minWidth: 100 },
         { id: 'Cantidad', name: 'Cantidad', field: 'Cantidad', formatter: Formatters.decimal, params: { minDecimal: 2, maxDecimal: 2 }, sortable: true, minWidth: 100, maxWidth: 100 }
      ];
      this.options = {
         datasetIdPropertyName: "CuotaDetalleId",
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         enableCheckboxSelector: true,
         enableFiltering: true,
         multiColumnSort: false,
         autoResize: {
            container: `#${container}`,
            maxHeight: 500,
            resizeDetection: 'container',
            applyResizeToContainer: true,
            bottomPadding: 10,
         },
         rowSelectionOptions: {
            selectActiveRow: false
         }
      };
   }

   treeFormatter: Formatter = (row, cell, value, columDef, dataContext, grid) => {
      return value;
   };
}