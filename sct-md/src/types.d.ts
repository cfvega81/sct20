import { TipoConciliacion } from "models/viajes";

export interface ObtenerContrareciboOptions {
    traerHijosInactivos: boolean;
}

export interface RegistrarBancoModel {
    nombre: string;
    cuenta: string;
}

export interface GenerarChequeModel {
    bancoId: number;
    liquidacionId: number;
    fechaGeneracion: Date;
    cuenta: string;
    noCheque: string;
}

export interface GenerarTransferModel {
    bancoId: number;
    liquidacionId: number;
    fechaGeneracion: Date;
    cuenta: string;
    referencia: string;
}

export interface EntregarPolizaModel {
    liquidacionId: number;
}

export interface ConciliacionViajeRequest {
    tipo: TipoConciliacion;
    folio?: number;
    id?: number;
}