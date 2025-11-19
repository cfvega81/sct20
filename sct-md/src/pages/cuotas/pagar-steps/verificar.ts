import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { PagarCuotaRequest } from "models/cuotas";
import moment from "moment";
import { PermisoServices } from "services/permiso-services";
import { SocioServices } from "services/socio-services";

moment.locale('es-mx');

@inject(EventAggregator, PermisoServices, SocioServices)
export class Verificar implements IStepFlow<PagarCuotaRequest> {
   name: string = "verificar";
   errorMessage: string;
   model: PagarCuotaRequest;
   subs: Subscription;

   constructor(private ea: EventAggregator, private permisoSvc: PermisoServices, private socioSvc: SocioServices) {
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

   next() {
      var rq = new MoveAction<PagarCuotaRequest>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "finalizar";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
