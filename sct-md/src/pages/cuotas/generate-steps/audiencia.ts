import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaAudiencia, GenerarCuotaModel } from "models/cuotas";

@inject(EventAggregator)
export class Audiencia implements IStepFlow<GenerarCuotaModel> {
   name: string = "audiencia";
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
      if (this.model.audiencia == null) {
         this.errorMessage = "Debe seleccionar la audiencia a quien va la cuota";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = new GenerarCuotaModel();
   }

   audienciaSocios() {
      this.model.audiencia = CuotaAudiencia.Socios;
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "cardinal";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   audienciaConcesion() {
      this.model.audiencia = CuotaAudiencia.Concesiones;
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionarPermiso";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
