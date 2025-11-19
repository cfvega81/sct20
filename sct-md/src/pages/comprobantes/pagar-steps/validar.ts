import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { FlowConstants, IStepFlow, MoveAction } from "components/flow";
import Enumerable from "linq";
import { PagarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator, Router)
export class Validar implements IStepFlow<PagarComprobanteModel> {
   title = "Validación de pagos";
   name = "validar";
   errorMessage = "";
   model: PagarComprobanteModel;
   subs: Subscription;
   folios: any[];

   constructor(private readonly ea: EventAggregator, _router: Router) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      ea.publish(FlowConstants.REGISTER, {
         flow: this,
      });
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
      this.folios = Enumerable.from(this.model.distribuciones)
         .select((e) => e.folio)
         .distinct()
         .toArray();
   }

   next() {
      const rq = new MoveAction<PagarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "fin";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
