import { Config, Configuration } from 'components/config';
import { FeServices } from 'services/fe-services';
import { PacAdd } from './pac-add';
import { DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import Enumerable from 'linq';
import { FloatControlOptions } from 'pages/helpers/float-control';
import { Authorizate } from 'pages/auth/authorizate';
import { Router } from 'aurelia-router';
import { PLATFORM } from 'aurelia-framework';
PLATFORM.moduleName('./pac-add');

@inject(EventAggregator, Config, DialogService, FeServices, Router)
export class Pac extends PageBase {
   modelo: any = {};
   proveedores: Array<any> = [];
   ambientes: Array<any> = [];
   cfg: Configuration;
   paths: Configuration;

   constructor(ea: EventAggregator, config: Config, private ds: DialogService, private feServices: FeServices, private router: Router) {
      super(ea);
      this.proveedores.push('No seleccionado');
      this.proveedores.push('Solución factible');
      this.ambientes.push('No seleccionado');
      this.ambientes.push('Pruebas');
      this.ambientes.push('Productivo');
      this.modelo.pacs = [];
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   attached() {
      var fopt = new FloatControlOptions();
      fopt.showCancel = false;
      fopt.textOk = "Guardar";
      fopt.context = this;
      fopt.canExecute = this.puedeGuardar;
      fopt.ok = this.guardar;
      this.setActions(fopt);

      (async () => {
         let res = await this.feServices.obtenerConfigFe();
         if (res.status) {
            this.modelo = res.data;
            this.modelo.pacs = this.modelo.pacs || [];
         }
         else {
            this.notify('warning', 'No se pudo obtener la configuración de FE');
         }
      })();
   }

   detached() {
      this.clearActions();
   }

   puedeGuardar() {
      const result = Enumerable.from(this.modelo.pacs)
         .where((e: any) => e.user != null || e.pass != null || e.url != null || e.urlUtil != null)
         .where((e: any) => e.user != "" || e.pass != "" || e.url != "" || e.urlUtil != "")
         .any();
      return result;
   }

   async guardar() {
      const onclose = await this.ds.open({
         viewModel: Authorizate, model: {
            url: this.paths.apis.fe.guardarConfigFE
         }, lock: true
      }).whenClosed();
      if (!onclose.wasCancelled) {
         let request = {
            token: onclose.output,
            model: this.modelo
         };
         let res = await this.feServices.guardarConfigFE(request);
         this.notify(res.status ? 'success' : 'danger', res.message);
         this.router.navigateToRoute('e-facturacion');
      }
   }

   async addPac() {
      let onClose = await this.ds.open({ viewModel: PacAdd, model: {}, lock: true }).whenClosed();
      if (!onClose.wasCancelled) {
         let modelo = onClose.output;
         if (!Enumerable.from(this.modelo.pacs).where((e: any, i) => e.ambiente == modelo.ambiente && e.proveedor == modelo.proveedor).any()) {
            this.modelo.pacs.push(modelo);
         }
      }
   }

   async edit(info, array: Array<any>, index) {
      let model = Object['assign']({}, info);
      let onClose = await this.ds.open({ viewModel: PacAdd, model, lock: true }).whenClosed();
      if (!onClose.wasCancelled) {
         array.splice(index, 1);
         array.push(onClose.output);
      }
   }

   async remove(array: Array<any>, index) {
      array.splice(index, 1);
   }
}
