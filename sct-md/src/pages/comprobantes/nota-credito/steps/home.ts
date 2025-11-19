/* eslint-disable @typescript-eslint/no-explicit-any */
import { inject } from "aurelia-dependency-injection";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import {
   AgregarNotaCreditoModel,
   DatosComprobante,
   GenerarNotaCreditoModel,
   ResumenNotaCredito,
} from "models/comprobantes";

const injected = [EventAggregator];

@inject(...injected)
export class Home implements IStepFlow<GenerarNotaCreditoModel> {
   name = "home";
   errorMessage: string;
   model: GenerarNotaCreditoModel;
   subs: Subscription;
   parameter: any;

   constructor(private readonly ea: EventAggregator) {
      this.subs = this.ea.subscribe(
         `${FlowConstants.STEP}:${this.name}`,
         this.init
      );
      const rq = new RegisterAction<GenerarNotaCreditoModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   async init(
      _model: GenerarNotaCreditoModel,
      parameters: { [key: string]: any }
   ) {
      this.parameter = this.parameter ?? parameters;
      this.model = new GenerarNotaCreditoModel();
      this.model.informacion = new AgregarNotaCreditoModel();
      this.model.datosComprobante = new DatosComprobante();
      this.model.resumen = new ResumenNotaCredito();
      this.model.comprobante = this.parameter.comprobante;
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      return true;
   }

   next() {
      const rq = new MoveAction<GenerarNotaCreditoModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "merma";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
