import { autoinject, observable } from "aurelia-framework";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "../../../components/flow";
import {
   DatoCartaPorteAutotransporte,
   DatoCartaPorteMercancia,
   DatosCartaPorteViaje,
   GenerarCartaPorteModel,
} from "../../../models/comprobantes";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { TableEOptions } from "../../../resources/elements/table-e";
import { NotifyComponent } from "../../../components/notify-component";
import { CurrencyHandler } from "../../../components/html-events";
import { SocioServices } from "../../../services/socio-services";
import { DialogService } from "aurelia-dialog";
import { Socios } from "../../search/socios";
import { AddQuantityMerchaMulti } from "./components/add-quantity-mercha-multi";

@autoinject
export class s02DataTravels implements IStepFlow<GenerarCartaPorteModel> {
   options: TableEOptions;

   title = "Registro de viajes";
   name = "s02-data-travels";
   errorMessage: string;
   model: GenerarCartaPorteModel;
   subs: Subscription;
   camiones = [];
   camion: any;
   selected: DatosCartaPorteViaje;

   precioPorUnidad: CurrencyHandler;

   errors: any;
   @observable calcularRetencion: boolean;

   constructor(
      private readonly ea: EventAggregator,
      private readonly ds: DialogService,
      private readonly notifier: NotifyComponent,
      private readonly socioSvc: SocioServices
   ) {
      this.precioPorUnidad = new CurrencyHandler(this, async (value) => {
         this.model.precioPorUnidad = value;
      });

      this.initTableE();
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      const msg = [];
      this.errors = {};
      let txt = "";
      if (this.model.precioPorUnidad <= 0) {
         txt = "No ha definido la precio por unidad de transporte.";
         msg.push(txt);
         this.errors.precioPorUnidad = txt;
      }
      if (this.model.viajes.length == 0) {
         txt = "No capturado viajes, debe capturar por lo menos uno.";
         msg.push(txt);
      }

      if (msg.length) {
         const lis = msg
            .map((m) => `<li>${m}</li>`)
            .reduce((p, c) => `${p}${c}`, "");
         this.errorMessage = `<ul>${lis}</ul>`;
      }

      return msg.length == 0;
   }

   init(model: GenerarCartaPorteModel, parameters?: { [key: string]: any }) {
      this.model = model;
      this.model.viajes = this.model.viajes ?? [];
      this.model.precioPorUnidad = this.model.precioPorUnidad ?? 0;
      this.calcularRetencion = true;
      this.selected = {cardinalidad: this.model.cardinalidad, tipoGeneracion: this.model.tipoGeneracion};
   }

   next() {
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = "2";
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "s03-cfdi-data";
      this.ea.publish(FlowConstants.MOVE2, rq);      
   }

   async buscarSocio() {
      const res = await this.ds
         .open({
            viewModel: Socios,
            model: { tieneCamiones: true },
            lock: false,
         })
         .whenClosed();
      if (res.wasCancelled) {
         return;
      }
      this.selected.socioId = res.output.socio.socioId;
      this.selected.socio = res.output.socio.razonSocial;
      this.selected.socioModel = res.output.socio;
      this.selected.camionId = 0;
      this.selected.camion = "";
      this.selected.camionModel = null;
      this.camion = null;
      await this.getTrucks();
   }

   async getTrucks() {
      this.camiones = [];
      const res = await this.socioSvc.getTrucks(this.selected.socioId);
      if (!res.status) {
         this.notifier.warning(res.message);
         return;
      }

      if (!res.data.length) {
         this.notifier.warning("Este socio no tiene camiones asignados 🔥");
         return;
      }

      this.camiones = res.data;
   }

   calcularRetencionChanged(nv, ov) {
      this.model.calcularRetencion = nv;
   }

   initTableE() {
      this.options = {
         columns: [
            {
               header: "Socio",
               size: "col-9",
               property: "socio",
            },
            {
               header: "Camión",
               size: "col-2",
               property: "camion",
            },
            {
               header: "",
               size: "col-1",
               property: "cantidad",
               isAction: true,
               actions: [
                  {
                     action: async (i) => {
                        const self = this;
                        this.notifier.confirm(
                           "Quitar Viaje",
                           "¿Deseas quitar el viaje?",
                           () => {
                              self.model.viajes.splice(
                                 self.model.viajes.indexOf(i),
                                 1
                              );
                           },
                           () => {}
                        );
                     },
                     class: "offset-1 col-5 text-danger",
                     context: this,
                     icon: "fa-trash",
                     title: "Quitar viaje",
                  },
               ],
            },
         ],
      };
   }

   async add() {
      if (this.camion) {
         this.selected.camion = this.camion.numero;
         this.selected.camionId = this.camion.camionId;
         this.selected.camionModel = this.camion;
      } else {
         this.selected.camion = null;
         this.selected.camionId = 0;
         this.selected.camionModel = null;
      }


      const msg = [];
      let txt = "";
      if (!this.selected.socioId || this.selected.socioId < 1) {
         txt = "Debe seleccionar al socio.";
         msg.push(txt);
      }
      if (!this.selected.camionId || this.selected.camionId < 1) {
         txt = "Debe seleccionar el camión.";
         msg.push(txt);
      }
      
      if (msg.length) {
         const lis = msg
            .map((m) => `<li>${m}</li>`)
            .reduce((p, c) => `${p}${c}`, "");
         this.notifier.warning(`<ul>${lis}</ul>`);
         return;
      }

      this.selected.mercancias  = this.selected.mercancias || new DatoCartaPorteMercancia();
      this.selected.autotransporte = this.selected.autotransporte || new DatoCartaPorteAutotransporte();

      const page = await this.ds.open({ viewModel: AddQuantityMerchaMulti, model: this.selected, lock: true }).whenClosed();
      if (page.wasCancelled) {
         this.notifier.warning('Se ha cancelado el registro de las cantidades de mercancia');
         return;
      }

      this.model.viajes.push({ ...this.selected });
      this.selected = {cardinalidad: this.model.cardinalidad, tipoGeneracion: this.model.tipoGeneracion};
      this.camiones = [];
      this.camion = null;
   }
}
