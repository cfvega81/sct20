import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { GenerarComprobanteModel } from "models/comprobantes";
import { SocioServices } from 'services/socio-services';
import { CuotaService } from 'services/cuota-service';
import { CuotaPorPagarModel } from 'models/cuotas';
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';
import Enumerable from 'linq';
import { observable } from 'aurelia-binding';

@inject(EventAggregator, SocioServices, CuotaService)
export class SeleccionCuotasSocio implements IStepFlow<GenerarComprobanteModel> {
   name: string = "seleccionCuotasSocio";
   errorMessage: string;
   model: GenerarComprobanteModel;
   items: Array<CuotaPorPagarModel>;
   @observable allSelected: boolean;
   subs: Subscription;

   constructor(private ea: EventAggregator, private socioSvc: SocioServices, private cuotaSvc: CuotaService) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   allSelectedChanged(nv: boolean, ov: boolean) {
      if (nv) {
         this.model.idsParaTimbrar = this.items.map(e => e.cuotaId);
         this.model.resumen.aTimbrar = this.items.map(e => e.concepto);
         this.model.resumen.total = Enumerable.from(this.items).sum(e => e.importe);
      } else {
         this.model.idsParaTimbrar = [];
         this.model.resumen.aTimbrar = [];
         this.model.resumen.total = 0;
      }
   }

   isSelected(coutaId): string {
      var b = Enumerable.from(this.model.idsParaTimbrar).where((el: number, nd: number) => el == coutaId).any();
      return b ? 'selected' : '';
   }

   avanzar() {
      var rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "datos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      const res = this.model.idsParaTimbrar != null && this.model.idsParaTimbrar.length > 0;
      if (res) {
         const ids = Enumerable.from(this.model.idsParaTimbrar);
         this.model.resumen.aTimbrar = Enumerable.from(this.items).where(e => ids.contains(e.cuotaId)).select(e => e.concepto).toArray();
         this.model.resumen.total = Enumerable.from(this.items).where(e => ids.contains(e.cuotaId)).sum(e => e.importe);
      }
      return res;
   }

   async init(model: GenerarComprobanteModel) {
      this.model = model;
      this.model.idsParaTimbrar = [];
      this.model.resumen.aTimbrar = [];
      this.allSelected = false;
      await this.initGrid();
   }

   async initGrid() {
      let res = await this.cuotaSvc.pagadasSocioSinComprobante(this.model.idsBuscar[0]);
      if (res.status == 1) {
         this.items = res.data.map(e => CuotaPorPagarModel.map(e));
      }
   }
}
