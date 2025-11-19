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
   DatoCartaPorteMercancia,
   GenerarCartaPorteModel,
   TipoCardinalidadCartaPorte,
   TipoGeneracionCartaPorte,
} from "models/comprobantes";
import { TableENumericFormat, TableEOptions } from "resources/elements/table-e";
import { AddMerchandise } from "./components/add-merchandise";
import { forEach } from "mathjs";
PLATFORM.moduleName("./components/add-merchandise");

@inject(EventAggregator, DialogService, NotifyComponent)
export class S05LetterMerchandise implements IStepFlow<GenerarCartaPorteModel> {
   title = "Carta porte - mercancias";
   name = "s05-letter-merchandise";
   errorMessage = "Debe existir por lo menos una mercancia registrada.";
   model: GenerarCartaPorteModel;
   subs: Subscription;
   options: TableEOptions;
   items: Array<DatoCartaPorteMercancia> = [];

   constructor(
      private ea: EventAggregator,
      private ds: DialogService,
      private notify: NotifyComponent
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   async init(model: GenerarCartaPorteModel) {
      this.model = model;
      this.model.datosCartaPorte.mercancias =
         this.model.datosCartaPorte.mercancias ?? [];
      await this.initTableE();
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      const q = Enumerable.from(this.items);
      this.model.datosCartaPorte.mercancias = this.items;
      if (this.model.cardinalidad == TipoCardinalidadCartaPorte.Simple) {
         const merca = this.model.datosCartaPorte.mercancias[0];
         for (const viaje of this.model.viajes) {
            viaje.mercancias =
               viaje.mercancias ?? new DatoCartaPorteMercancia();
            viaje.mercancias.pesoKG = merca.pesoKG;
            viaje.mercancias.cantidad = merca.cantidad;
         }
      }
      return q.any();
   }

   next() {
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = "2";
      rq.from = this.name;
      rq.model = this.model;
      rq.to =
         this.model.cardinalidad == TipoCardinalidadCartaPorte.Simple
            ? "s06-letter-transport"
            : "end";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   async initTableE() {
      this.options = {
         columns: [
            {
               header: "Producto",
               size: "col-4",
               property: "producto",
            },
            {
               header: "Cve. Unidad",
               size: "col-1",
               property: "unidadCode",
            },
            {
               header: "Descripción",
               size: "col-4",
               property: "descripcion",
            },
            {
               header: "Cantidad",
               size: "col-1",
               property: "cantidad",
            },
            {
               header: "Peso en KG",
               size: "col-1",
               property: "pesoKG",
               render: TableENumericFormat,
            },
            {
               header: "",
               size: "col-1",
               property: "productoCode",
               isAction: true,
               actions: [
                  {
                     action: async (i) => {
                        await this.edit(i);
                     },
                     class: "col-5 text-warning",
                     context: this,
                     icon: "fa-edit",
                     title: "Editar mercancia",
                  },
                  {
                     action: async (i) => {
                        const self = this;
                        this.notify.confirm(
                           "Quitar mercancia",
                           "¿Deseas quitar la mercancia?",
                           () => {
                              self.items.splice(self.items.indexOf(i), 1);
                           },
                           () => {}
                        );
                     },
                     class: "offset-1 col-5 text-danger",
                     context: this,
                     icon: "fa-trash",
                     title: "Quitar mercancia",
                  },
               ],
            },
         ],
      };
   }

   async add(model: DatoCartaPorteMercancia) {
      model = model || new DatoCartaPorteMercancia();
      model.cardinalidad = this.model.cardinalidad;
      model.version = this.model.versionCartaPorte;

      if (this.model.tipoGeneracion == TipoGeneracionCartaPorte.ConViaje && this.model.cardinalidad == TipoCardinalidadCartaPorte.Simple) {
         model.cantidad = this.model.viajes[0].viajeModel.cantidad;
         model.pesoKG = model.cantidad * 1000;
      }

      const q = Enumerable.from(this.model.datosCartaPorte.ubicaciones);
      model.origenes = q
         .where((e) => e.tipo == "Origen")
         .select((e) => e.code)
         .toArray();
      model.destinos = q
         .where((e) => e.tipo == "Destino")
         .select((e) => e.code)
         .toArray();
      const page = await this.ds
         .open({ viewModel: AddMerchandise, model, lock: true })
         .whenClosed();
      if (page.wasCancelled) {
         this.notify.warning("Se ha cancelado el registro de la mercancia");
         return;
      }
      await this.validateMerchandise(page.output);
   }

   async edit(model: DatoCartaPorteMercancia) {
      if (!model) {
         this.notify.warning("No ha seleccionado mercancia a editar.");
         return;
      }
      const page = await this.ds
         .open({ viewModel: AddMerchandise, model, lock: true })
         .whenClosed();
      if (page.wasCancelled) {
         this.notify.warning("Se ha cancelado el registro de la mercancia");
         return;
      }
      await this.validateMerchandise(page.output, true);
   }

   async validateMerchandise(model: DatoCartaPorteMercancia, isEdit?: boolean) {
      if (!isEdit) {
         this.items.push(model);
      }
   }
}
