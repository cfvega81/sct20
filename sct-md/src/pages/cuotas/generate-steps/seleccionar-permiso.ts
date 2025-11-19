import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaDimension, GenerarCuotaModel } from "models/cuotas";
import { Permiso } from "pages/search/permiso";

@inject(EventAggregator, DialogService)
export class SeleccionarPermiso implements IStepFlow<GenerarCuotaModel> {
   name: string = "seleccionarPermiso";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;
   permiso: any;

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
      if (this.model.ids.length < 1) {
         this.errorMessage = "Debe seleccionar la concesión a la que se aplicará la cuota";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      this.model.ids = [];
      this.permiso = null;
      this.model.dimension = null;
   }

   async buscarPermiso() {
      const res = await this.ds.open({ viewModel: Permiso, model: {}, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.permiso = {
         permisoId: res.output.permisoId,
         numero: res.output.numero,
      };
      this.model.dimension = CuotaDimension.Por_Concesion;
      this.model.items = [`${this.permiso.numero}`];
      this.model.ids = [this.permiso.permisoId];
   }

   next() {
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "datos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
