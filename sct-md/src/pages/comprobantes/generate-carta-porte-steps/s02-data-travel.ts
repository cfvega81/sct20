import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject, observable } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "../../../components/flow";
import { CurrencyHandler } from "../../../components/html-events";
import { DatosCartaPorteViaje, GenerarCartaPorteModel } from "../../../models/comprobantes";
import { SocioServices } from "../../../services/socio-services";
import { Socios } from "../../search/socios";

@autoinject
export class S02DataTravel implements IStepFlow<GenerarCartaPorteModel> {
   title = "Registro de datos del viaje";
   name = "s02-data-travel";
   errorMessage: string;
   model: GenerarCartaPorteModel;
   subs: Subscription;
   camiones = [];
   camion: any;
   viaje: DatosCartaPorteViaje;

   precioPorUnidad: CurrencyHandler;

   errors: any;
   @observable calcularRetencion: boolean;

   constructor(
      private ea: EventAggregator,
      private ds: DialogService,
      private socioSvc: SocioServices,
      private notify: NotifyComponent
   ) {
      this.precioPorUnidad = new CurrencyHandler(
         this,
         async (value) => {
            this.model.precioPorUnidad = value;
         }
      );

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
   
      if (this.viaje.socioId < 1) {
         txt = "No ha seleccionado al socio.";
         msg.push(txt);
         this.errors.socio = txt;
      }
      if (this.viaje.camionId < 1) {
         txt = "No ha seleccionado al camion.";
         msg.push(txt);
         this.errors.camion = txt;
      }
      if(this.viaje.referencia == null || this.viaje.referencia == undefined || this.viaje.referencia.trim().length == 0) {
         txt = "No ha especificado la referencia del viaje.";
         msg.push(txt);
         this.errors.referencia = txt;
      }
      if (this.model.precioPorUnidad <= 0) {
         txt = "No ha definido la precio por unidad de transporte.";
         msg.push(txt);
         this.errors.precioPorUnidad = txt;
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
      this.viaje = { cardinalidad: this.model.cardinalidad, tipoGeneracion: this.model.tipoGeneracion };
      this.viaje.camionId = 0;
      this.viaje.socioId = 0;
      if (this.model.viajes.length) {
         const v = (this.model.viajes[0] as DatosCartaPorteViaje);
         this.viaje.socioId = v.socioId;
         this.viaje.socio = v.socio;
         this.viaje.camionModel = v.camionModel;
         this.viaje.camionId = v.camionId;
         this.viaje.camion = v.camion;
         this.viaje.camionModel = v.camionModel;
         this.viaje.referencia = v.referencia;
      }
      this.model.precioPorUnidad = this.model.precioPorUnidad ?? 0;
      this.calcularRetencion = true;
   }

   next() {
      if (this.camion) {
         this.viaje.camion = this.camion.numero;
         this.viaje.camionId = this.camion.camionId;
         this.viaje.camionModel = this.camion;
      } else 
      {
         this.viaje.camion = null;
         this.viaje.camionId = 0;
         this.viaje.camionModel = null;
      }

      this.model.viajes.length = 0;
      this.model.viajes.push(this.viaje);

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
      this.viaje.socioId = res.output.socio.socioId;
      this.viaje.socio = res.output.socio.razonSocial;
      this.viaje.socioModel = res.output.socio;
      this.viaje.camionId = 0;
      this.viaje.camion = "";
      this.viaje.camionModel = null;
      this.camion = null;
      await this.getTrucks();
   }

   async getTrucks() {
      this.camiones = [];
      const res = await this.socioSvc.getTrucks(this.viaje.socioId);
      if (!res.status) {
         this.notify.warning(res.message);
         return;
      }

      if (!res.data.length) {
         this.notify.warning("Este socio no tiene camiones asignados 🔥");
         return;
      }

      this.camiones = res.data;
   }
   
   calcularRetencionChanged(nv, ov) {
      this.model.calcularRetencion = nv;
   }
}
