import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaCardinalidad, GenerarCuotaModel } from "models/cuotas";

@inject(EventAggregator)
export class Cardinal implements IStepFlow<GenerarCuotaModel> {
   name: string = "cardinal";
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
      if (this.model.cardinalidad == null) {
         this.errorMessage = "Debe seleccionar la cardinalidad de los socios";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      this.model.cardinalidad = null;

   }

   cardinalSocio() {
      this.model.cardinalidad = CuotaCardinalidad.Un_Socio;
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionarSocio";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   cardinalSocios() {
      this.model.cardinalidad = CuotaCardinalidad.Muchos_Socios;
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionarSocios";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
