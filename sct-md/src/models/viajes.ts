import { AureliaGridInstance, Column, Formatter, Formatters, GridOption } from "aurelia-slickgrid";
import { Calculadora, SaldoModel } from "components/calculadora";
import { MotivoCancelacionModel } from "./comprobantes";

export class ContrarecibosGrid {
    options: GridOption;
    columnDefinitions: Column[];
    aureliaGrid!: AureliaGridInstance;

    constructor() {
        const self = this;
        this.columnDefinitions = [
            { id: 'folio', name: 'Folio', field: 'folio', sortable: true, minWidth: 150, maxWidth: 250, /*formatter: this.treeFormatter*/ },
            { id: 'socio', name: 'Socio', field: 'socio', sortable: true, minWidth: 100 },
            { id: 'cantidad', name: 'Cantidad', field: 'cantidad', formatter: Formatters.decimal, params: { minDecimal: 4, maxDecimal: 4 }, sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'descripcion', name: 'Descripción', field: 'descripcion', cssClass: '', sortable: true, minWidth: 100 },
            { id: 'prexuni', name: 'Precio x Unidad', field: 'precioUnidad', formatter: Formatters.dollar, sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'importe', name: 'Importe', field: 'subTotal', formatter: Formatters.dollar, sortable: true, minWidth: 100, maxWidth: 100 },
        ];
        this.options = {
            datasetIdPropertyName: "contrareciboViajeDetalleId",
            enableAutoResize: true,
            enableCellNavigation: true,
            enableRowSelection: true,
            enableCheckboxSelector: true,
            enableFiltering: true,
            enableTreeData: true,
            multiColumnSort: false,
            autoResize: {
                container: "#grid-contrarecibo-viaje-slickgrid-container",
                bottomPadding: 10,
            },
            rowSelectionOptions: {
                selectActiveRow: false
            },
            treeDataOptions: {
                columnId: "folio",
                parentPropName: "detalle",
                levelPropName: "treeLevel"
            }
        };
    }

    treeFormatter: Formatter = (row, cell, value, columDef, dataContext, grid) => {
        return value;
    };
}

export class ContrarecibosMultiGrid {
    options: GridOption;
    columnDefinitions: Column[];
    aureliaGrid!: AureliaGridInstance;

    constructor() {
        const self = this;
        this.columnDefinitions = [
            { id: 'sel', field: 'checked', excludeFromColumnPicker: true, excludeFromGridMenu: true, excludeFromHeaderMenu: true, formatter: Formatters.checkmarkMaterial, minWidth: 40, width: 40, maxWidth: 40 },
            { id: 'folio', name: 'Folio', field: 'folio', sortable: true, minWidth: 150, maxWidth: 250, /*formatter: this.treeFormatter*/ },
            { id: 'socio', name: 'Socio', field: 'socio', sortable: true, minWidth: 100 },
            { id: 'cantidad', name: 'Cantidad', field: 'cantidad', formatter: Formatters.decimal, params: { minDecimal: 4, maxDecimal: 4 }, sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'descripcion', name: 'Descripción', field: 'descripcion', cssClass: '', sortable: true, minWidth: 100 },
            { id: 'prexuni', name: 'Precio x Unidad', field: 'precioUnidad', formatter: Formatters.dollar, sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'importe', name: 'Importe', field: 'subTotal', formatter: Formatters.dollar, sortable: true, minWidth: 100, maxWidth: 100 },
        ];
        this.options = {
            datasetIdPropertyName: "contrareciboViajeDetalleId",
            enableAutoResize: true,
            enableCellNavigation: true,
            enableRowSelection: true,
            multiSelect: true,
            enableCheckboxSelector: true,
            enableFiltering: true,
            enableTreeData: true,
            multiColumnSort: false,
            checkboxSelector: {
               hideSelectAllCheckbox: true
            },
            autoResize: {
                container: "#grid-contrarecibo-viaje-multi-slickgrid-container",
                bottomPadding: 10,
            },
            rowSelectionOptions: {
                selectActiveRow: false
            },
            treeDataOptions: {
                columnId: "folio",
                parentPropName: "detalle",
                levelPropName: "treeLevel"
            }
        };
    }

    treeFormatter: Formatter = (row, cell, value, columDef, dataContext, grid) => {
        return value;
    };
}

export enum OperacionEnum {
    CalcularContrareciboViaje = 1,
    ValidarBoletaDisponible = 2,
    CalcularOrdenTrabajo = 3,
}

export enum ViajeTipoBusqueda {
   Folio = 1,
   Socio = 2,
}

export enum ViajeEstatus {
   Todos = 0,
   Generada = 1,
   Cancelada = 2
}

export class BuscarContrareciboV2Request {
    socioId?: number;
    folio?: number;
    fechaDesde?: Date;
    fechaHasta?: Date;
    tipo: ViajeTipoBusqueda;
    estatus: ViajeEstatus;
}

export class BuscarContrareciboRequest {
    clienteId?: number;
    socioId?: number;
    boleta?: number;
    folio?: number;
    camion?: string;
    pedido?: string;
    fechaDesde?: Date;
    fechaHasta?: Date;
}

export class BuscarContrareciboResponse {
    clienteRazonSocial: string;
    clienteRfc: string;
    clienteId: number;
    socioRazonSocial: string;
    socioRfc: string;
    socioId: number;
    contrareciboViajeId: number;
    folio: number;
    serie: string;
    contrareciboViajeDetalleId: number;
    referencia: string;
    camionNumero: string;
    camionId: number;
    fechaId: number;
    fecha: Date;
    id: number;
}

export class BuscarContrarecibo2Response  {
    estatusContrarecibo: number;
    estatusViaje: number;
    clienteRazonSocial: string;
    clienteRfc: string;
    clienteId: number;
    socioRazonSocial: string;
    socioRfc: string;
    socioId: number;
    contrareciboViajeId: number;
    folio: number;
    serie: string;
    contrareciboViajeDetalleId: number;
    referencia: string;
    camionNumero: string;
    camionId: number;
    fechaId: number;
    fecha: Date;
}


export class RegistrarContrareciboViaje {
    socioId: number;
    clienteId: number;
    clienteRFC: string;
    socioRFC: string;
    descripcion: string;
    saldo: SaldoModel;
    detalle: RegistrarContraReciboViajeDetalleRequest[];
}

export class RegistrarContraReciboViajeDetalleRequest {
    id: string;
    camionId: number;
    numeroCamion: string;
    placasCamion: string;
    permisoId: number;
    numeroPermiso: string;
    referencia: string;
    descripcion: string;
    saldo: SaldoModel;
}

export class EditarContrareciboViaje {
    contrareciboId: number;
    socioId: number;
    clienteId: number;
    folio: number;
    serie: string;
    clienteRFC: string;
    socioRFC: string;
    descripcion: string;
    saldo: SaldoModel;
    estatus: number;
    detalle: EditarContraReciboViajeDetalleRequest[];
}

export class EditarContraReciboViajeDetalleRequest {
    contrareciboDetalleId: number;
    id: string;
    camionId: number;
    numeroCamion: string;
    placasCamion: string;
    permisoId: number;
    numeroPermiso: string;
    referencia: string;
    descripcion: string;
    estatus: number;
    saldo: SaldoModel;
    puedeEditar: boolean;
    estaSucio: boolean;
}

export class EditModel {
    descriptions: string[];
    socioId: number;
    precioUnitario: number;
    calculadora: Calculadora;
    saldo: SaldoModel;
    detalle: EditarContraReciboViajeDetalleRequest;
    referencias: ViajeReferencia[];
}


export class ViajeReferencia {
    id: number;
    referencia: string;
}

export class CancelarContrareciboViaje {
    contrareciboId: number;
    motivo: MotivoCancelacionModel
}

export class RegistrarOrdenTrabajoRequest {
    clienteId: number;
    subTotal: number;
    impuestosRetenidos: number;
    impuestosTrasladados: number;
    total: number;
    detalle: RegistrarOrdenTrabajoDetalleRequest[];
}

export class RegistrarOrdenTrabajoDetalleRequest {
    contrareciboViajeId: number;
    contrareciboViajeDetalleId: number;
}

export class RegistrarOrdenTrabajoResponse {
    folio: number;
    serie: string;
    subTotal: number;
    impuestosRetenidos: number;
    impuestosTrasladados: number;
    total: number;
}

export class ObtenerOrdenTrabajoResponse {
    clienteId: number;
    razonSocial: string;
    rfc: string;
    folio: number;
    id: number;
    serie: string;
    fechaRegistroId: number;
    fecha: Date;
    subTotal: number;
    impuestosRetenidos: number;
    impuestosTrasladados: number;
    total: number;
}

export class ObtenerOrdenTrabajoDetalleResponse {

}

export class ConsultarViajesRequest {
    clienteId: number;
    contrarecibos: number[];
    ordenesTrabajo: number[];
    tipo: ConsultarViajeTipo;
}

export enum ConsultarViajeTipo {
    PorContrarecibos = 1,
    PorOrdenesTrabajo = 2,
    PorContrarecibosDetalle = 3,
    PorOrdenesTrabajoDetalle = 4,
    PorContrarecibosPadreHijo = 5,
}

export enum TipoConciliacion {
    Viaje = 1,
    Factura = 2,
    Liquidacion = 3
}
