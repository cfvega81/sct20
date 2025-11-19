//#region Enumeradores
export enum TipoComprobanteEnum {
   Cuotas = 1,
   Viajes = 2,
}

export enum CardinalidadEnum {
   Uno = 1,
   Muchos = 2,
}

export enum TipoComprobanteViajeEnum {
   Contrarecibos = 1,
   OrdenesTrabajo = 2,
}

export enum ModoComprobanteEnum {
   ComprobanteUnico = 1,
   ComprobanteIndividual = 2,
}

export enum TipoImpuesto {
   Tasa = 1,
   Cuota = 2,
}

export enum TipoDistribucion {
   Lineal = 1,
   Igual = 2,
}

export enum NotaCreditoEstatus {
   Activo = 1,
   Inactivo = 0,
}

export enum TipoGeneracionCartaPorte {
   ConViaje = 1,
   SinViaje = 2
}

export enum TipoCardinalidadCartaPorte {
   Simple = 1,
   Multiple = 2
}
//#endregion

//#region comprobantes
export class CancelarComprobanteModel {
   detalle: CancelarComprobanteDetalleModel[];
   motivo: string;
   motivoCancelacion: string;
}

export class CancelarComprobanteDetalleModel {
    uuid: string;
    folio: string;
    razonSocial: string;
    rfc: string;
}

export class GenerarComprobanteModel {
   tipo?: TipoComprobanteEnum;
   tipoViaje?: TipoComprobanteViajeEnum;
   cardinalidad?: CardinalidadEnum;
   modo?: ModoComprobanteEnum;
   datosComprobante: DatosComprobante;
   idsParaTimbrar: Array<number>;
   agregarInformacionBoleta: boolean;

   idsBuscar: Array<number>;
   idsBuscar2doNivel: Array<number>;
   resumen: ResumenComprobante;
}

export class DatosComprobante {
   moneda: string;
   formaPago: string;
   cuenta: string;
   metodoPago: string;
   usoCFDI: string;
   condicionesDePago: string;
   notas: string;
}

export class ResumenComprobante {
   socios: Array<string>;
   aTimbrar: Array<string>;
   total: number;
   moneda: string;
   formaPago: string;
   metodoPago: string;
   usoCFDI: string;
   cliente: string;
}

export class ConfiguracionComprobante {
   tipo: string;
   claveProdServ: string;
   prodServ: string;
   claveProdServCartaPorte: string;
   prodServCartaPorte: string;
   claveUnidad: string;
   unidad: string;
   traslados: ConfiguracionComprobanteImpuesto[] = [];
   retenciones: ConfiguracionComprobanteImpuesto[] = [];
}

export class ConfiguracionCancelacion {
   ToCancel: number[];
   ToPending: number[];
   ToReject: number[];
   ToActive: number[];
}

export class ConfiguracionComprobanteImpuesto {
   impuesto: string;
   claveImpuesto: string;
   tasaOCuota: number;
   tipo: TipoImpuesto;
}

export class MotivoCancelacionModel {
   motivo: string;
   motivoComprobante: string;
}
//#endregion

//#region carta porte
export class GenerarCartaPorteModel {
   clienteId: number | undefined;
   tipoGeneracion: TipoGeneracionCartaPorte;
   cardinalidad: TipoCardinalidadCartaPorte;

   datosComprobante: DatosComprobante;
   datosCartaPorte: DatosCartaPorte;
   
   versionCfdi: string;
   versionCartaPorte: string;

   cliente: string;
   moneda: string;
   formaPago: string;
   metodoPago: string;
   usoCFDI: string;
   cantidad: number;
   producto: string;

   precioPorUnidad: number;
   calcularRetencion: boolean;
   viajes: Array<DatosCartaPorteViaje>;
}

export class DatosCartaPorteViaje {
   tipoGeneracion: TipoGeneracionCartaPorte;
   cardinalidad: TipoCardinalidadCartaPorte;

   viaje?: string;
   camion?: string;
   socio?: string;
   permiso?: string;

   camionId?: number;
   socioId?: number;
   permisoId?: number;
   socioModel?: any;
   camionModel?: any;
   viajeId?: number;
   viajeModel?: any;

   referencia?: string;

   mercancias?: DatoCartaPorteMercancia;
   autotransporte?: DatoCartaPorteAutotransporte;
   figurasTransporte?: Array<DatoCartaPorteFiguraTransporte>;
}

export class DatosCartaPorte {
   ubicaciones: Array<DatoCartaPorteUbicacion>;
   mercancias: Array<DatoCartaPorteMercancia>;
}

export class DatoCartaPorteUbicacion {
   tipo: string;
   code: string;
   rfc: string;
   distancia?: number;
   fechaHora: Date;
   paisCode: string;
   codigoPostal: string;
   estadoCode: string;
   municipioCode: string;
   localidadCode: string;
   version?: string;

   pais: string;
   estado: string;
   municipio: string;
   localidad: string;
}

export class DatoCartaPorteMercancia {
   productoCode: string;
   descripcion: string;
   cantidad: number;
   unidadCode: string;
   pesoKG: number;
   transportadas: Array<DatoCartaPorteMercanciaTransportada>;
   cardinalidad: TipoCardinalidadCartaPorte;

   version?: string;
   producto: string;
   unidad: string;
   origenes: string[];
   destinos: string[];
}

export class DatoCartaPorteMercanciaTransportada {
   cantidad: number;
   origen: string;
   destino: string;
}

export class DatoCartaPorteAutotransporte {
   tipoPermisoCode: string;
   numeroPermiso: string;
   configuracionVehicularCode: string;
   placas: string;
   modelo: string;
   aseguradora: string;
   numeroPoliza: string;

   tipoPermiso: string;
   configuracionVehicular: string;
   pesoBruto: number;
}

export class DatoCartaPorteFiguraTransporte {
   tipoCode: string;
   rfc: string;
   numeroLicencia: string;
   nombre: string;
   paisCode: string;
   codigoPostal: string;
   estadoCode: string;

   version?: string;
   tipo: string;
   pais: string;
   estado: string;
}
//#endregion

//#region pago comprobante
export class PagarComprobanteModel {
   resumen: ResumenPagarComprobanteModel;

   cliente: any;
   pagos: RegistroPagoModel[];
   distribuciones: RegistrarDistribucionModel[];
}

export class ResumenPagarComprobanteModel {
   aPagar: string[];
   comprobantes: any[];
}

export class RegistroPagoModel {
   formaDePago: any;
   cantidad: number;
   referencia: string;
   pendiente: number;
   selected: boolean;
   fechaPago: Date;
}

export class RegistrarDistribucionModel {
   selected: boolean;
   folio: string;

   fechaPago: Date;
   uuid: string;
   formaDePago: string;
   referencia: string;
   cantidad: number;
   porcentaje: number;
}

export class CodeName {
   code: string;
   name: string;
}

type CodePermiso = CodeName & { noPermiso: string; }

type NameAseguradora = Pick<CodeName, "name"> & { poliza: string };

export class CartaPorteDefaults {
   tipoFigura: CodeName;
   tipoPermiso: CodePermiso;
   tipoCamion: CodeName;
   aseguradora: NameAseguradora;
}
//#endregion

//#region nota de credito
export class GenerarNotaCreditoModel {
   datosComprobante: DatosComprobante;
   informacion: AgregarNotaCreditoModel;
   resumen: ResumenNotaCredito;
   // eslint-disable-next-line @typescript-eslint/no-explicit-any
   comprobante: any;
}

export class ResumenNotaCredito {
   moneda: string;
   formaPago: string;
   metodoPago: string;
   usoCFDI: string;
   cliente: string;
}

export class AgregarNotaCreditoModel {
   uuid: string;
   clienteId: number;
   subTotal: number;
   retenciones: number;
   traslados: number;
   total: number;
   calcularImpuestos: boolean;
   excluirRetenciones: boolean;
   fechaGeneracion: Date;
   horaGeneracion: Date;
   detalle: AgregarNotaCreditoDetalleModel[] = [];
}

export class AgregarNotaCreditoDetalleModel {
   descripcion: string;
   importe: number;
}
//#endregion
