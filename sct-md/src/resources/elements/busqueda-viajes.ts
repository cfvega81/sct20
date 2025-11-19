import * as momentLoad from "moment";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject, bindable, bindingMode } from "aurelia-framework";
import { ViajeServices } from "../../services/viaje-services";
import { PageBase } from "../../components/page-base";
import { ViajeEstatus, ViajeTipoBusqueda } from "../../models/viajes";

const moment = momentLoad.default;

@autoinject
export class BusquedaViajes extends PageBase {
   @bindable showFolio = true;
   @bindable showSocio = true;
   @bindable socio: any;

   @bindable({ defaultBindingMode: bindingMode.twoWay })
   tipoBusqueda: ViajeTipoBusqueda;
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   estatus: ViajeEstatus;
   @bindable({ defaultBindingMode: bindingMode.twoWay })
   data = [];

   folio: number;
   fechaDesde: Date | string;
   fechaHasta: Date | string;

   constructor(ea: EventAggregator, private svc: ViajeServices) {
      super(ea, false);
   }

   attached(): void {
      this.tipoBusqueda = this.tipoBusqueda ?? ViajeTipoBusqueda.Folio;
      this.estatus = this.estatus ?? ViajeEstatus.Todos;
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
         const fechaDesde = !this.fechaDesde ? moment("01/01/1900", "dd/mm/yyyy") : moment(this.fechaDesde);
         const fechaHasta = !this.fechaHasta ? moment("31/12/2900", "dd/mm/yyyy") : moment(this.fechaHasta);
         const res = await this.svc.buscar2({
            folio: this.folio,
            fechaDesde: fechaDesde.toDate(),
            fechaHasta: fechaHasta.toDate(),
            socioId: this.socio?.socioId,
            estatus: this.estatus,
            tipo: this.tipoBusqueda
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

