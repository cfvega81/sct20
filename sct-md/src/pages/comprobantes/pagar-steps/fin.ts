import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { FinishAction, FlowConstants, IStepFlow } from "components/flow";
import { PagarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator, Router)
export class Fin implements IStepFlow<PagarComprobanteModel> {
   name = "fin";
   errorMessage = "";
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
      return true;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
   }

   async finalizar() {
      const fa = new FinishAction<PagarComprobanteModel>();
      fa.model = this.model;
      fa.action = "guardar";
      this.ea.publish(FlowConstants.FINISH, fa);
   }
}
