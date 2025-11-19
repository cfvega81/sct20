import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaDimension, CuotaPeriodo, GenerarCuotaModel } from "models/cuotas";
import moment from "moment";

@inject(EventAggregator)
export class DimensionSocios implements IStepFlow<GenerarCuotaModel> {
   name: string = "dimensionSocios";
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
      if (this.model.dimension == null) {
         this.errorMessage = "Debe seleccionar la dimensión de las cuotas a generar";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
   }

   dimensionAlSocio() {
      this.model.dimension = CuotaDimension.Por_Socio;
      this.next();
   }

   dimensionALasConcesiones() {
      this.model.dimension = CuotaDimension.Por_Concesion;
      this.next();
   }

   next() {
      this.model.periodo = CuotaPeriodo.Unico;
      this.model.fechaInicial = new Date();
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "datos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
