import Enumerable from 'linq';
import { inject } from 'aurelia-dependency-injection';
import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { FeServices } from 'services/fe-services';
import { DatosComprobante } from "models/comprobantes";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';
import { SettingsServices } from 'services/settings-services';
import { Contable } from 'models/settings';
import { PagarCuotaRequest } from 'models/cuotas';

@inject(EventAggregator, FeServices, SettingsServices)
export class DatosCfdi implements IStepFlow<PagarCuotaRequest> {
   name: string = "datos-cfdi";
   errorMessage: string = "Debes especificar todos los datos de la pantalla.";
   model: PagarCuotaRequest;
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

   constructor(private ea: EventAggregator, private feServices: FeServices, private settingSvc: SettingsServices) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<PagarCuotaRequest>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   async initArrays() {
      let res = null;
      const fn = function (enumerable: Enumerable.IEnumerable<unknown>): any[] {
         return enumerable.select((e: any, i) => e.data.rootElement).orderBy((e: any) => e.name).toArray();
      };

      res = await this.feServices.obtenerTodos('cfdi', this.ver, 'mon');
      this.monedas = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos('cfdi', this.ver, 'fdp');
      this.formasDePago = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos('cfdi', this.ver, 'mdp');
      this.metodosDePago = fn(Enumerable.from(res));

      res = await this.feServices.obtenerTodos('cfdi', this.ver, 'usc');
      this.usosCfdi = fn(Enumerable.from(res));
   }

   selectedMon() {
      this.model.moneda = Enumerable.from(this.monedas).where((e: any, i) => e.code == this.model.datosComprobante.moneda).select((e: any, i) => e.name).first();
   }

   selectedFdp() {
      this.model.formaPago = Enumerable.from(this.formasDePago).where((e: any, i) => e.code == this.model.datosComprobante.formaPago).select((e: any, i) => e.name).first();
   }

   selectedMdp() {
      this.model.metodoPago = Enumerable.from(this.metodosDePago).where((e: any, i) => e.code == this.model.datosComprobante.metodoPago).select((e: any, i) => e.name).first();
   }

   selectedUso() {
      this.model.usoCFDI = Enumerable.from(this.usosCfdi).where((e: any, i) => e.code == this.model.datosComprobante.usoCFDI).select((e: any, i) => e.name).first();
   }

   validate(): boolean {
      return this.model.datosComprobante != null
         && this.model.datosComprobante.moneda != null
         && this.model.datosComprobante.formaPago != null
         && this.model.datosComprobante.metodoPago != null
         && this.model.datosComprobante.usoCFDI != null
         && (!this.requiereCuenta || (this.requiereCuenta && this.model.datosComprobante.cuenta != null && this.model.datosComprobante.cuenta != ''));
   }

   avanzar() {
      if (this.model.datosComprobante.formaPago == "01") {
         this.model.datosComprobante.cuenta = "Efectivo";
      }
      var rq = new MoveAction<PagarCuotaRequest>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "verificar";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   async init(model: PagarCuotaRequest) {
      this.dicFormaPago = {
         1: { key: '01', value: 'Efectivo' },
         2: { key: '99', value: 'Por definir' },
      };

      this.dicMetodoPago = {
         1: { key: 'PUE', value: 'Pago en una sola exhibición' },
         2: { key: 'PPD', value: 'Pago en parcialidades o diferido' },
      };

      this.model = new PagarCuotaRequest();
      this.model.datosComprobante = new DatosComprobante();
      this.model.datosComprobante.moneda = 'MXN';
      this.model.datosComprobante.formaPago = this.dicFormaPago[1].key;
      this.model.datosComprobante.cuenta = '';
      this.model.datosComprobante.metodoPago = this.dicMetodoPago[1].key;
      this.model.datosComprobante.usoCFDI = 'G03';
      this.model.moneda = 'Peso Mexicano';
      this.model.formaPago = this.dicFormaPago[1].value;
      this.model.metodoPago = this.dicMetodoPago[1].value;
      this.model.usoCFDI = 'Gastos en general';
      const res = await this.settingSvc.get("contable");
      const cont = res.data.data.rootElement as Contable;
      this.ver = cont.versionComprobante;
      await this.initArrays();
   }

   get requiereCuenta(): boolean {
      const res = !this.formasDePago || !this.formasDePago.length || !this.model.datosComprobante || !this.model.datosComprobante.formaPago;
      if (res) return false;
      const formaPago = this.model.datosComprobante.formaPago;
      const fdp = Enumerable.from(this.formasDePago).where((e: any) => e.code == formaPago).firstOrDefault();
      return fdp.banked == 'Sí';
   }
}
