import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { GenerarCuotaModel } from "models/cuotas";
import { Socios } from "pages/search/socios";

@inject(EventAggregator, DialogService)
export class SeleccionarSocio implements IStepFlow<GenerarCuotaModel> {
   name: string = "seleccionarSocio";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;
   socio: any;

   constructor(private ea: EventAggregator, private ds: DialogService) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      var rq = new RegisterAction<GenerarCuotaModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      this.model.ids = this.model.ids || [];
      if (this.model.ids.length != 1) {
         this.errorMessage = "Debe seleccionar el socio al cual se aplicará la cuota";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      this.model.ids = [];
      this.socio = null;
   }

   async buscarSocio() {
      const res = await this.ds.open({ viewModel: Socios, model: {}, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.socio = {
         socioId: res.output.socio.socioId,
         rfc: res.output.socio.rfc,
         razonSocial: res.output.socio.razonSocial,
      };
      this.model.items = [`${this.socio.razonSocial} (${this.socio.rfc})`];
      this.model.ids = [this.socio.socioId];
   }

   next() {
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "dimensionSocios";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
