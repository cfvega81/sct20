import { inject } from 'aurelia-dependency-injection';
import { EventAggregator, Subscription } from 'aurelia-event-aggregator';
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from 'components/flow';
import { CardinalidadEnum, GenerarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator)
export class DimmCuota implements IStepFlow<GenerarComprobanteModel> {
   name = "dimmCuota";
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

   cardinalSocio() {
      this.model.cardinalidad = CardinalidadEnum.Uno;
      const rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionSocio";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   cardinalSocios() {
      this.model.cardinalidad = CardinalidadEnum.Muchos;
      const rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionSocios";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      return this.model.cardinalidad == CardinalidadEnum.Uno || 
             this.model.cardinalidad == CardinalidadEnum.Muchos;
   }

   init(model: GenerarComprobanteModel) {
      this.model = model;
      this.model.cardinalidad = null;
   }

}
