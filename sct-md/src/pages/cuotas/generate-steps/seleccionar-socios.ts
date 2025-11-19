import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import { CuotaCardinalidad, CuotaDimension, CuotaSeleccion, GenerarCuotaModel } from "models/cuotas";
import { SociosMulti } from "pages/search/socios-multi";

@inject(EventAggregator, DialogService)
export class SeleccionarSocios implements IStepFlow<GenerarCuotaModel> {
   name: string = "seleccionarSocios";
   errorMessage: string;
   model: GenerarCuotaModel;
   subs: Subscription;
   socios: string;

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
      if (this.model.seleccion == null) {
         this.errorMessage = "Debe elegir un tipo de selección.";
         return false;
      }
      if (this.model.seleccion == CuotaSeleccion.Todos)
         return true;
      if (this.model.seleccion == CuotaSeleccion.Seleccion && this.model.ids.length < 1) {
         this.errorMessage = "Debe seleccionar a los socios a los cuales se aplicará la cuota";
         return false;
      }
      return true;
   }

   init(model: GenerarCuotaModel) {
      this.model = model;
      this.model.ids = []
      this.model.seleccion = null;
      this.model.items = [];
   }

   seleccionTodosSocios() {
      this.model.seleccion = CuotaSeleccion.Todos;
      this.next();
   }

   async buscarSocios() {
      const res = await this.ds.open({ viewModel: SociosMulti, model: {}, lock: false }).whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.model.items = [];
      this.model.ids = [];
      this.socios = null;
      this.model.seleccion = null;
      res.output.forEach(item => {
         const socio = {
            socioId: item.id,
            rfc: item.rfc,
            razonSocial: item.razonSocial,
         };
         this.model.items.push(`${socio.razonSocial} (${socio.rfc})`);
         this.model.ids.push(socio.socioId);
         this.socios = `Se han seleccionado ${this.model.items.length} socio(s)`;
         this.model.seleccion = CuotaSeleccion.Seleccion;
      });
   }

   next() {
      var rq = new MoveAction<GenerarCuotaModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "dimensionSocios";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
