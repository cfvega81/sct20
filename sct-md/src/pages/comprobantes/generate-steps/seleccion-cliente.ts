import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import { GenerarComprobanteModel } from "models/comprobantes";

@inject(EventAggregator, Router)
export class SeleccionCliente implements IStepFlow<GenerarComprobanteModel> {
   name = "seleccionCliente";
   errorMessage = "No ha seleccionado al cliente que se le va facturar.";
   model: GenerarComprobanteModel;
   subs: Subscription;
   // eslint-disable-next-line @typescript-eslint/no-explicit-any
   cliente: any;

   constructor(private ea: EventAggregator, private router: Router) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarComprobanteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   validate(): boolean {
      this.model.idsBuscar = [];
      if (this.cliente != null) {
         this.model.idsBuscar = [this.cliente.clienteId];
         this.model.resumen.cliente = `${this.cliente.razonSocial} (${this.cliente.rfc})`;
      }
      return this.model.idsBuscar != null && this.model.idsBuscar.length == 1;
   }

   init(model: GenerarComprobanteModel) {
      this.model = model;
      this.model.idsBuscar = [];
      this.model.idsParaTimbrar = [];
      this.model.resumen.socios = [];
      this.model.resumen.cliente = null;
      this.cliente = null;
   }
   detached() {
      this.subs.dispose();
   }

   avanzar() {
      const rq = new MoveAction<GenerarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "seleccionTipoFacturaViaje";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
