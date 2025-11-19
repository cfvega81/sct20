import { inject } from "aurelia-dependency-injection";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import {
   FinishAction,
   FlowConstants,
   IStepFlow,
   RegisterAction,
} from "components/flow";
import { GenerarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator)
export class Fin implements IStepFlow<GenerarComprobanteModel> {
   name = "fin";
   errorMessage: string;
   model: GenerarComprobanteModel;
   subs: Subscription;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   async generar() {
      const fa = new FinishAction<GenerarComprobanteModel>();
      fa.model = this.model;
      fa.action = "generar";
      this.ea.publish(FlowConstants.FINISH, fa);
   }

   validate(): boolean {
      return true;
   }
   init(model: GenerarComprobanteModel) {
      this.model = model;
   }
}
