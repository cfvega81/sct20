import { FloatControlOptions } from 'pages/helpers/float-control';
import { ImpuestoAdd } from './impuesto-add';
import { DialogService } from 'aurelia-dialog';
import { FeServices } from 'services/fe-services';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from 'components/page-base';
import { observable, inject, PLATFORM } from 'aurelia-framework';
import { ConfiguracionComprobante, ConfiguracionComprobanteImpuesto, TipoImpuesto } from 'models/comprobantes';
import { Router } from 'aurelia-router';
const $ = require('jquery');
PLATFORM.moduleName('./impuesto-add');

@inject(EventAggregator, DialogService, FeServices, Router)
export class Viajes extends PageBase {
   modelo: ConfiguracionComprobante;
   @observable productoCarta: any;
   @observable producto: any;
   @observable unidad: any;
   @observable versionCfdi: string;
   readonly tipo: string = "viaje";

   constructor(ea: EventAggregator, private ds: DialogService, private feServices: FeServices, private router: Router) {
      super(ea);
      this.modelo = new ConfiguracionComprobante();
      this.modelo.tipo = this.tipo;
   }

   async productoChanged() {
      this.modelo.claveProdServ = this.producto.code;
      this.modelo.prodServ = this.producto.name;
   }

   async productoCartaChanged() {
      this.modelo.claveProdServCartaPorte = this.productoCarta.code;
      this.modelo.prodServCartaPorte = this.productoCarta.name;
   }

   async unidadChanged() {
      this.modelo.claveUnidad = this.unidad.code;
      this.modelo.unidad = this.unidad.name;
   }

   async versionCfdiChanged() {
      if (this.versionCfdi != '') {
         this.modelo.tipo = `${this.tipo}_${this.versionCfdi.replace('.', '_')}`;
         await this.actualizarOrigenDatos(this.modelo.tipo);
      }
   }

   async actualizarOrigenDatos(tipoCuota: string) {
      let res = await this.feServices.obtenerConfigComprobante(tipoCuota);
      this.modelo = res.data;
      this.modelo.tipo = tipoCuota;
      this.producto = { code: this.modelo.claveProdServ, name: this.modelo.prodServ };
      this.productoCarta = { code: this.modelo.claveProdServCartaPorte, name: this.modelo.prodServCartaPorte }
      this.unidad = { code: this.modelo.claveUnidad, name: this.modelo.unidad };
   }

   attached() {
      var fopt = new FloatControlOptions();
      fopt.showCancel = false;
      fopt.textOk = "Guardar";
      fopt.context = this;
      fopt.canExecute = this.puedeGuardar;
      fopt.ok = this.guardar;
      this.setActions(fopt);
   }

   async addImpuesto() {
      let res = await this.ds.open({ viewModel: ImpuestoAdd, model: { ver: this.versionCfdi }, lock: true }).whenClosed()
      if (!res.wasCancelled) {
         let impuesto = new ConfiguracionComprobanteImpuesto();
         impuesto.impuesto = res.output.impuesto.name;
         impuesto.claveImpuesto = res.output.impuesto.code;
         impuesto.tasaOCuota = res.output.importe;
         impuesto.tipo = res.output.factor == 'Tasa' ? TipoImpuesto.Tasa : TipoImpuesto.Cuota;

         if (res.output.tipoImpuesto == 'ret') {
            this.modelo.retenciones.push(impuesto);
         } else {
            this.modelo.traslados.push(impuesto);
         }
      }
   }

   puedeGuardar() {
      return +
         this.modelo.claveProdServ != null
         && this.modelo.claveProdServCartaPorte != null
         && this.modelo.claveUnidad != null
         && (this.modelo.retenciones.length > 0
            || this.modelo.traslados.length > 0
         );
   }

   async guardar() {
      let res = await this.feServices.guardarConfigComprobante(this.modelo);
      if (!res.status) {
         this.alert(res.message);
         return;
      }
      this.success(res.message);
      this.router.navigateToRoute('e-facturacion');
   }

   detached() {
      this.clearActions();
   }

   quitar(array: Array<ConfiguracionComprobanteImpuesto>, ndx: number) {
      array.splice(ndx, 1);
   }
}