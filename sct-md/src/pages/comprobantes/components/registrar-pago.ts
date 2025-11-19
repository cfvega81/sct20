/* eslint-disable @typescript-eslint/no-this-alias */
import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { CurrencyHandler, ToUpper } from "components/html-events";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import { RegistroPagoModel } from "models/comprobantes";
import { Contable } from "models/settings";
import moment from "moment";
import numeral from "numeral";
import { FeServices } from "services/fe-services";
import { SettingsServices } from "services/settings-services";

@inject(EventAggregator, DialogController, SettingsServices, FeServices)
export class RegistrarPago extends PageBase {
   title = "Registrar pago";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   model: RegistroPagoModel;
   ccantidad: CurrencyHandler;
   // eslint-disable-next-line @typescript-eslint/no-empty-function
   CaseEvent = (_evt: KeyboardEvent): void => {};
   ver: string;
   pagoTotal: number;
   formatCantidad = "$0,0.";

   formasDePago = [];
   selectOptionsFdp: any;

   constructor(
      ea: EventAggregator,
      private readonly dc: DialogController,
      private readonly settingSvc: SettingsServices,
      private readonly feSvc: FeServices
   ) {
      super(ea, true);
      this.model = new RegistroPagoModel();
      this.model.fechaPago = new Date();
      const self = this;
      this.CaseEvent = ToUpper;
      this.ccantidad = new CurrencyHandler(
         this,
         async (value) => {
            self.model.cantidad = value;
         },
         18,
         2,
         this.formatCantidad
      );
      (async () => {
         const res = await this.settingSvc.get("contable");
         const cont = res.data.data.rootElement as Contable;
         this.ver = cont.versionComprobante;
         await this.init();
      })();
   }

   async init() {
      let res = null;
      const isBanked = Enumerable.from(["si", "sí", "Si", "Sí"]);
      const fnA = function (data: any): any {
         data.banked = isBanked.contains(data.banked);
         return data;
      };
      const fn = function (enumerable: Enumerable.IEnumerable<unknown>): any[] {
         return enumerable
            .select((e: any, i) => fnA(e.data.rootElement))
            .orderBy((e: any) => e.name)
            .toArray();
      };

      res = await this.feSvc.obtenerTodos("cfdi", this.ver, "fdp");
      this.formasDePago = fn(Enumerable.from(res));
   }

   activate(params, _routeConfig, _navigationInstruction) {
      this.pagoTotal = params.total;
   }

   pagarTotal() {
      this.model.cantidad = this.pagoTotal;
      const element: any = document.querySelector("input[data-cantidad]");
      element.value = numeral(this.pagoTotal).format(
         `${this.formatCantidad}00`
      );
   }

   ok() {
      const mntFecha = moment(this.model.fechaPago);
      if (!mntFecha.isValid()) {
         this.warning("Debe especificar una fecha valida.");
         return;
      }

      if (mntFecha.isAfter(moment())) {
         this.warning("La fecha no puede ser mayor que el día de hoy.");
         return;
      }

      if (!this.model.formaDePago) {
         this.warning("Debe especificar la forma de pago.");
         return;
      }

      if (!(this.model.cantidad > 0)) {
         this.warning("Debe especificar la cantidad del pago.");
         return;
      }

      if (this.model.formaDePago.code === "01") {
         this.model.referencia = "01";
      }

      if (!this.model.referencia) {
         this.warning("Debe especificar la referencia del pago.");
         return;
      }

      this.model.pendiente = this.model.cantidad;

      this.dc.ok(this.model);
   }
}
