import { FeServices } from 'services/fe-services';
import { DialogController } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import Enumerable from 'linq';
import { observable } from 'aurelia-framework';

@inject(EventAggregator, DialogController, FeServices)
export class ImpuestoAdd extends PageBase {
   info: any;
   @observable impuesto: any;
   importes = [];
   factores = [];
   tipos = [];
   tiposImpuesto = [];
   tacs = [];
   tasa: any;
   ver: string;

   constructor(ea: EventAggregator, private dc: DialogController, private feServices: FeServices) {
      super(ea, true);
   }

   activate(data) {
      this.info = data;
      this.ver = data.ver;
   }

   get mostrarFijos() {
      return this.info.tipo == 'Fijo';
   }

   get mostrarRangos() {
      return this.info.tipo == 'Rango';
   }

   async impuestoChanged(newV: any, oldV: any) {
      this.info.impuesto = newV;
      if (newV == null) {
         this.tacs = [];
         this.factores = [];
         return;
      }
      this.tacs = await this.feServices.obtenerTodos('cfdi', this.ver, 'tac', 'taxi', newV.name);
      this.llenarFactores();
   }

   llenarFactores() {
      this.factores = [];
      this.tipos = [];
      this.importes = [];
      this.tasa = null;
      this.info.factor = null;
      this.info.tipo = null;
      this.info.importe = null;
      this.info.tipoImpuesto = null;
      this.factores = Enumerable.from(this.tacs).select((e, i) => e.data.rootElement.factor)
         .distinct()
         .toArray();
   }

   llenarTipos() {
      if (!this.info.factor) return;
      this.tipos = [];
      this.importes = [];
      this.tasa = null;
      this.info.tipo = null;
      this.info.importe = null;
      this.info.tipoImpuesto = null;
      this.tipos = Enumerable.from(this.tacs).where((e, i) => e.data.rootElement.factor == this.info.factor)
         .select((e, i) => e.data.rootElement.type)
         .distinct()
         .toArray();
   }

   llenarImportes() {
      if (!this.info.factor || !this.info.tipo) return;
      this.importes = [];
      this.tasa = null;
      this.info.importe = null;
      this.info.tipoImpuesto = null;
      if (this.info.tipo == 'Rango') { this.seleccionarTasa(); return; };
      this.importes = Enumerable.from(this.tacs).where((e, i) => e.data.rootElement.factor == this.info.factor && e.data.rootElement.type == this.info.tipo)
         .select((e, i) => e.data.rootElement.maxValue)
         .distinct()
         .toArray();
   }

   seleccionarTasa() {
      let q = Enumerable.from(this.tacs).where((e, i) => e.data.rootElement.factor == this.info.factor && e.data.rootElement.type == this.info.tipo)
         .select((e, i) => e.data.rootElement);

      if (this.info.tipo == 'Rango')
         this.tasa = q.first();
      else {
         this.tasa = q.where((e, i) => e.maxValue == this.info.importe).first();
      }
   }

   get verRetencion() {
      return this.tasa != null && this.tasa.retention == 'Sí';
   }

   get verTraslado() {
      return this.tasa != null && this.tasa.translate == 'Sí';
   }

   get desabilitado() {
      return this.tasa == null || this.info.tipoImpuesto == null;
   }

   ok() {
      this.info.importe = this.info.importe || 0;
      this.dc.ok(this.info);
   }
}
