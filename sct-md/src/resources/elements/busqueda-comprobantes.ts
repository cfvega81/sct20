import { EventAggregator } from "aurelia-event-aggregator";
import { bindable, bindingMode, inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import * as momentLoad from "moment";
import { ComprobantesServices } from "services/comprobantes-service";
const moment = momentLoad.default;

@inject(EventAggregator, ComprobantesServices)
export class BusquedaComprobantes extends PageBase {
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   tipoBusqueda: ComprobanteTipoBusqueda;
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   tipoComprobante: ComprobanteTipo;
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   estatus: ComprobanteEstatus;
   permiso: number;
   folio: number;
   fechaDesde: Date | string;
   fechaHasta: Date | string;
   @bindable cliente: any;
   @bindable({ defaultBindingMode: bindingMode.twoWay }) porPagar: boolean;
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   data: BuscarComprobanteResponse[] = [];
   @bindable showFolio = true;
   @bindable showCliente = true;
   @bindable showSocio = true;
   @bindable({ defaultBindingMode: bindingMode.twoWay }) comprobantesSinViaje = false;

   constructor(ea: EventAggregator, private svc: ComprobantesServices) {
      super(ea, false);
   }

   attached() {
      this.tipoBusqueda = this.tipoBusqueda ?? ComprobanteTipoBusqueda.Folio;
      this.tipoComprobante = this.tipoComprobante ?? ComprobanteTipo.Todos;
      this.estatus = this.estatus ?? ComprobanteEstatus.Todos;
   }

   get isTodosEnabled(): boolean {
      const res = this.calculateVisibility(1);
      return res;
   }

   get isViajeEnabled(): boolean {
      const res = this.calculateVisibility(3);
      if (res && this.tipoBusqueda == ComprobanteTipoBusqueda.Cliente)
         this.tipoComprobante = ComprobanteTipo.Viajes;
      return res;
   }

   get isCuotaEnabled(): boolean {
      const res = this.calculateVisibility(5);
      if (res && this.tipoBusqueda == ComprobanteTipoBusqueda.Socio)
         this.tipoComprobante = ComprobanteTipo.Cuotas;
      return res;
   }

   calculateVisibility(numero): boolean {
      const res = (numero | this.tipoBusqueda) === numero;
      return res;
   }

   validaFechaDesde() {
      if (
         !this.validaFechas(
            "La fecha desde no puede ser mayor que la fecha hasta."
         )
      ) {
         this.fechaDesde = null;
      }
   }

   validaFechaHasta() {
      if (
         !this.validaFechas(
            "La fecha hasta no puede ser menor que la fecha desde."
         )
      ) {
         this.fechaHasta = null;
      }
   }

   validaFechas(msg: string) {
      const m1 = moment(this.fechaDesde);
      const m2 = moment(this.fechaHasta);
      if (m1.isValid() && m2.isValid() && m1.isAfter(m2)) {
         this.notify("warning", msg);
         return false;
      }
      return true;
   }

   limpiarFechas() {
      this.fechaDesde = null;
      this.fechaHasta = null;
   }

   async buscar() {
      try {
         const res = await this.svc.buscar({
            folio: this.folio,
            clienteId: this.cliente?.clienteId,
            socioId: null,
            comprobantesSinViaje: this.comprobantesSinViaje,
            fechaDesde: this.fechaDesde == "" ? null : this.fechaDesde,
            fechaHasta: this.fechaHasta == "" ? null : this.fechaHasta,
            tipoBusqueda: this.tipoBusqueda,
            tipoComprobante: this.tipoComprobante,
            porPagar: this.porPagar,
            estatus: this.estatus,
         });
         if (res.status) {
            this.data = res.data;
            this.notify("success", res.message);
         } else {
            this.notify("warning", res.message);
         }
      } catch (error) {
         this.notify("alert", error);
      }
   }
}

export class BuscarComprobanteResponse {
   id: number;
   uuid: string;
   folio: string;
   tipo: ComprobanteTipo;
   razonSocial: string;
   fecha: Date;
   subTotal: number;
   impuestosTrasladados: number;
   impuestosRetenidos: number;
   total: number;
   pagado: number;
   porPagar: number;
}

export enum ComprobanteTipoBusqueda {
   Folio = 1,
   Cliente = 2,
   Socio = 4,
}

export enum ComprobanteTipo {
   Todos = 0,
   Viajes = 1,
   Cuotas = 2,
   Normales = 3,
}

export enum ComprobanteEstatus {
   Todos = 0,
   Generada = 1,
   Pagada = 2,
   Cancelada = 3,
}
