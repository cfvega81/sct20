import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import { NotifyComponent } from "components/notify-component";
import Enumerable from "linq";
import {
   DatoCartaPorteFiguraTransporte,
   DatosCartaPorteViaje,
   GenerarCartaPorteModel,
} from "models/comprobantes";
import { TableEOptions } from "resources/elements/table-e";
import { AddTransportFigure } from "./components/add-transport-figure";
PLATFORM.moduleName("./components/add-transport-figure");

@inject(EventAggregator, NotifyComponent, DialogService)
export class S07LetterFigures implements IStepFlow<GenerarCartaPorteModel> {
   title = "Carta Porte - Figuras de transporte";
   name = "s07-letter-figures";
   errorMessage = "Debe existir por lo menos una figura de transporte.";
   model: GenerarCartaPorteModel;
   subs: Subscription;
   options: TableEOptions;
   items: Array<DatoCartaPorteFiguraTransporte> = [];
   selected: DatosCartaPorteViaje;

   constructor(
      private ea: EventAggregator,
      private notify: NotifyComponent,
      private ds: DialogService
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   async init(model: GenerarCartaPorteModel) {
      this.model = model;
      this.selected = this.model.viajes[0];
      this.selected.figurasTransporte = this.selected.figurasTransporte ?? [];
      await this.initTableE();
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      this.model.viajes[0].figurasTransporte = this.items;
      const q = Enumerable.from(this.items);
      return q.any();
   }

   next() {
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = "2";
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "end";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   async initTableE() {
      this.options = {
         columns: [
            {
               header: "Tipo",
               size: "col-2",
               property: "tipo",
            },
            {
               header: "N° Licencia",
               size: "col-2",
               property: "numeroLicencia",
            },
            {
               header: "R.F.C.",
               size: "col-2",
               property: "rfc",
            },
            {
               header: "País",
               size: "col-2",
               property: "pais",
            },
            {
               header: "C.P.",
               size: "col-1",
               property: "codigoPostal",
            },
            {
               header: "Estado",
               size: "col-2",
               property: "estado",
            },
            {
               header: "",
               size: "col-1",
               property: "tipoCode",
               isAction: true,
               actions: [
                  {
                     action: async (i) => {
                        await this.edit(i);
                     },
                     class: "col-5 text-warning",
                     context: this,
                     icon: "fa-edit",
                     title: "Editar figura de transporte",
                  },
                  {
                     action: async (i) => {
                        const self = this;
                        this.notify.confirm(
                           "Quitar figura de transporte",
                           "¿Deseas quitar la figura de transporte?",
                           () => {
                              self.items.splice(self.items.indexOf(i), 1);
                           },
                           () => {}
                        );
                     },
                     class: "offset-1 col-5 text-danger",
                     context: this,
                     icon: "fa-trash",
                     title: "Quitar figura de transporte",
                  },
               ],
            },
         ],
      };
   }

   async add(model: DatoCartaPorteFiguraTransporte) {
      model = model || new DatoCartaPorteFiguraTransporte();
      model.version = this.model.versionCartaPorte;
      const page = await this.ds
         .open({
            viewModel: AddTransportFigure,
            model: {
               model,
               id: this.model.viajes[0].socioId,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.notify.warning(
            "Se ha cancelado el registro de la figura de transporte"
         );
         return;
      }
      await this.validateTransportFigure(page.output);
   }

   async edit(model: DatoCartaPorteFiguraTransporte) {
      if (!model) {
         this.notify.warning(
            "No ha seleccionado figura de transporte a editar."
         );
         return;
      }
      const page = await this.ds
         .open({
            viewModel: AddTransportFigure,
            model: {
               model,
               id: this.model.viajes[0].socioId,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.notify.warning(
            "Se ha cancelado el registro de la figura de transporte"
         );
         return;
      }
      await this.validateTransportFigure(page.output, true);
   }

   async validateTransportFigure(
      model: DatoCartaPorteFiguraTransporte,
      isEdit?: boolean
   ) {
      if (!isEdit) {
         this.items.push(model);
      }
   }
}
