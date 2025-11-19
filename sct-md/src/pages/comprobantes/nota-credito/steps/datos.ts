/* eslint-disable @typescript-eslint/no-explicit-any */
import { inject } from "aurelia-dependency-injection";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import Enumerable from "linq";
import { DatosComprobante, GenerarNotaCreditoModel } from "models/comprobantes";
import { Contable } from "models/settings";
import { FeServices } from "services/fe-services";
import { SettingsServices } from "services/settings-services";

@inject(EventAggregator, FeServices, SettingsServices)
export class Datos implements IStepFlow<GenerarNotaCreditoModel> {
   name = "datos";
   errorMessage = "Debes especificar todos los datos de la pantalla.";
   model: GenerarNotaCreditoModel;
   subs: Subscription;
   ver: string;

   monedas = [];
   formasDePago = [];
   metodosDePago = [];
   usosCfdi = [];

   dicFormaPago: any;
   dicMetodoPago: any;

   selectOptionsMon: any;
   selectOptionsFdp: any;
   selectOptionsMdp: any;
   selectOptionsUso: any;

   constructor(
      private ea: EventAggregator,
      private feServices: FeServices,
      private settingSvc: SettingsServices
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarNotaCreditoModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   async initArrays() {
      let res = null;
      const fn = function (enumerable: Enumerable.IEnumerable<unknown>): any[] {
         return enumerable
            .select((e: any, i) => e.data.rootElement)
            .orderBy((e: any) => e.name)
            .toArray();
      };

      res = await this.feServices.obtenerTodos("cfdi", this.ver, "mon");
      this.monedas = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos("cfdi", this.ver, "fdp");
      this.formasDePago = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos("cfdi", this.ver, "mdp");
      this.metodosDePago = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos("cfdi", this.ver, "usc");
      this.usosCfdi = fn(Enumerable.from(res));
   }

   selectedMon() {
      this.model.resumen.moneda = Enumerable.from(this.monedas)
         .where((e: any, i) => e.code == this.model.datosComprobante.moneda)
         .select((e: any, i) => e.name)
         .first();
   }

   selectedFdp() {
      this.model.resumen.formaPago = Enumerable.from(this.formasDePago)
         .where((e: any, i) => e.code == this.model.datosComprobante.formaPago)
         .select((e: any, i) => e.name)
         .first();
   }

   selectedMdp() {
      this.model.resumen.metodoPago = Enumerable.from(this.metodosDePago)
         .where((e: any, i) => e.code == this.model.datosComprobante.metodoPago)
         .select((e: any, i) => e.name)
         .first();
   }

   selectedUso() {
      this.model.resumen.usoCFDI = Enumerable.from(this.usosCfdi)
         .where((e: any, i) => e.code == this.model.datosComprobante.usoCFDI)
         .select((e: any, i) => e.name)
         .first();
   }

   validate(): boolean {
      return (
         this.model.datosComprobante != null &&
         this.model.datosComprobante.moneda != null &&
         this.model.datosComprobante.formaPago != null &&
         this.model.datosComprobante.metodoPago != null &&
         this.model.datosComprobante.usoCFDI != null &&
         (!this.requiereCuenta ||
            (this.requiereCuenta &&
               this.model.datosComprobante.cuenta != null &&
               this.model.datosComprobante.cuenta != ""))
      );
   }

   avanzar() {
      const rq = new MoveAction<GenerarNotaCreditoModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "fin";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   async init(model: GenerarNotaCreditoModel) {
      this.model = model;
      this.model.datosComprobante = new DatosComprobante();
      this.model.datosComprobante.moneda = "MXN";
      this.model.datosComprobante.formaPago = "15";
      this.model.datosComprobante.cuenta = "";
      this.model.datosComprobante.metodoPago = "PUE";
      this.model.datosComprobante.usoCFDI = "G02";
      this.model.resumen.moneda = "Peso Mexicano";
      this.model.resumen.formaPago = "Condonación";
      this.model.resumen.metodoPago = "Pago en parcialidades o diferido";
      this.model.resumen.usoCFDI = "Devoluciones, descuentos o bonificaciones.";
      const res = await this.settingSvc.get("contable");
      const cont = res.data.data.rootElement as Contable;
      this.ver = cont.versionComprobante;
      this.initArrays();
   }

   get requiereCuenta(): boolean {
      const res =
         !this.formasDePago ||
         !this.formasDePago.length ||
         !this.model.datosComprobante ||
         !this.model.datosComprobante.formaPago;
      if (res) return false;
      const formaPago = this.model.datosComprobante.formaPago;
      const fdp = Enumerable.from(this.formasDePago)
         .where((e: any) => e.code == formaPago)
         .firstOrDefault();
      return fdp.banked == "Sí";
   }
}
