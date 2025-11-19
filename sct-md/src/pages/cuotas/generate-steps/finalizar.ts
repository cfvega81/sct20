import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FinishAction, FlowConstants, IStepFlow, RegisterAction } from "components/flow";
import { GenerarCuotaModel } from "models/cuotas";

@inject(EventAggregator)
export class Finalizar implements IStepFlow<GenerarCuotaModel> {
   name: string = "finalizar";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<GenerarCuotaModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
   }

   async finish() {
      var fa = new FinishAction<GenerarCuotaModel>();
      fa.model = this.model;
      fa.action = "generar";
      this.ea.publish(FlowConstants.FINISH, fa);
   }
}
