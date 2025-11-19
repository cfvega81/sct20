import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { FlowConstants, IStepFlow } from "components/flow";
import { PagarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator, Router)
export class None implements IStepFlow<PagarComprobanteModel> {
   name = "none";
   errorMessage: string;
   model: PagarComprobanteModel;
   subs: Subscription;

   constructor(private readonly ea: EventAggregator, _router: Router) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      ea.publish(FlowConstants.REGISTER, {
         flow: this,
      });
   }

   validate(): boolean {
      return true;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
   }
}
