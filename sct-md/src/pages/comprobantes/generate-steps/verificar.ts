import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-dependency-injection';
import { GenerarComprobanteModel } from "models/comprobantes";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';

@inject(EventAggregator)
export class Verificar implements IStepFlow<GenerarComprobanteModel> {
   name: string = "verificar";
   errorMessage: string;
   model: GenerarComprobanteModel;
   subs: Subscription;

   constructor(private ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   avanzar() {
      var rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "fin";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      return true;
   }

   init(model: GenerarComprobanteModel) {
      this.model = model;
   }

}
