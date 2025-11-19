import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { FlowConstants, IStepFlow, MoveAction } from "components/flow";
import {
   PagarComprobanteModel,
   ResumenPagarComprobanteModel,
} from "models/comprobantes";

@inject(EventAggregator, Router)
export class Home implements IStepFlow<PagarComprobanteModel> {
   name = "home";
   errorMessage = "Debe seleccionar al cliente.";
   model: PagarComprobanteModel;
   subs: Subscription;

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
      return this.model.cliente != null;
   }

   init(_model: PagarComprobanteModel) {
      this.model = new PagarComprobanteModel();
      this.model.resumen = new ResumenPagarComprobanteModel();
   }

   next() {
      const rq = new MoveAction<PagarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccion-comprobantes";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
