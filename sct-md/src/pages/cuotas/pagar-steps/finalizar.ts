import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FinishAction, FlowConstants, IStepFlow, RegisterAction } from "components/flow";
import { PagarCuotaRequest } from "models/cuotas";

@inject(EventAggregator)
export class Finalizar implements IStepFlow<PagarCuotaRequest> {
   name: string = "finalizar";
   errorMessage: string;
   model: PagarCuotaRequest;
   subs: Subscription;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<PagarCuotaRequest>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }

   init(model: PagarCuotaRequest) {
      this.model = model;
   }

   async finish() {
      var fa = new FinishAction<PagarCuotaRequest>();
      fa.model = this.model;
      fa.action = "ok";
      this.ea.publish(FlowConstants.FINISH, fa);
   }
}
