import { MotivoCancelacionModel } from "./comprobantes";


export class GenerarLiquidacionesModel {
    fechaPagoComprobante?: Date | string;
    socio?: { id: number, socioId: number, razonSocial: string, rfc: string };
    cliente?: { clienteId: number, razonSocial: string, rfc: string };
    folioComprobante?: string;
    folioPago?: string;
}

export class BusquedaLiquidacionesModel extends GenerarLiquidacionesModel {
    fechaLiquidacion?: Date | string;
    folioLiquidacion?: string;
    folioContrareciboViaje?: string;
}

export class CancelarLiquidacionModel {
    liquidacionId: number;
    motivo: MotivoCancelacionModel;
}

export enum TipoPoliza {
    Cheque = 1,
    Transferencia = 2
}