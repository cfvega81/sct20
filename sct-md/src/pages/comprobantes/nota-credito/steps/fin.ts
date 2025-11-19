import { inject } from "aurelia-dependency-injection";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import {
   FinishAction,
   FlowConstants,
   IStepFlow,
   RegisterAction,
} from "components/flow";
import { GenerarNotaCreditoModel } from "models/comprobantes";

@inject(EventAggregator)
export class Fin implements IStepFlow<GenerarNotaCreditoModel> {
   name = "fin";
   errorMessage: string;
   model: GenerarNotaCreditoModel;
   subs: Subscription;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarNotaCreditoModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }
   init(model: GenerarNotaCreditoModel) {
      this.model = model;
   }

   async generar() {
      const fa = new FinishAction<GenerarNotaCreditoModel>();
      fa.model = this.model;
      fa.action = "generar";
      this.ea.publish(FlowConstants.FINISH, fa);
   }
}
