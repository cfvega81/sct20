import { inject } from "aurelia-dependency-injection";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { Router } from "aurelia-router";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import {
   GenerarComprobanteModel,
   ResumenComprobante,
   TipoComprobanteEnum,
} from "models/comprobantes";

@inject(EventAggregator, Router)
export class Home implements IStepFlow<GenerarComprobanteModel> {
   name = "home";
   errorMessage: string;
   model: GenerarComprobanteModel;
   subs: Subscription;

   constructor(private ea: EventAggregator, private router: Router) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   audienciaCuotas() {
      this.model.tipo = TipoComprobanteEnum.Cuotas;
      const rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "dimmCuota";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   audienciaViajes() {
      this.model.tipo = TipoComprobanteEnum.Viajes;
      const rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionCliente";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   validate(): boolean {
      return (
         this.model.tipo == TipoComprobanteEnum.Cuotas ||
         this.model.tipo == TipoComprobanteEnum.Viajes
      );
   }

   init(model: GenerarComprobanteModel) {
      this.model = new GenerarComprobanteModel();
      this.model.resumen = new ResumenComprobante();
   }
}
