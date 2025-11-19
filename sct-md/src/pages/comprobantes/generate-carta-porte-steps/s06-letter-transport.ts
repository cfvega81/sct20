import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { CfvRegex } from "components/cfv-regex";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import { NotifyComponent } from "components/notify-component";
import {
   CartaPorteDefaults,
   DatoCartaPorteAutotransporte,
   DatosCartaPorteViaje,
   GenerarCartaPorteModel,
} from "models/comprobantes";
import { CamionServices } from "services/camion-services";
import { CurrencyHandler } from "../../../components/html-events";
import { SettingsServices } from "../../../services/settings-services";

@autoinject
export class S06LetterTransport implements IStepFlow<GenerarCartaPorteModel> {
   title = "Carta porte - Autotransporte";
   name = "s06-letter-transport";
   errorMessage = "Uno o mas campos no cumplen con las validaciones.";
   model: GenerarCartaPorteModel;
   subs: Subscription;
   tipoPermiso: any;
   configuracionVehicular: any;
   errors: any = {};
   vPesoBruto: number;
   pesoBruto: CurrencyHandler;
   selected: DatosCartaPorteViaje;

   constructor(
      private ea: EventAggregator,
      private readonly camionSvc: CamionServices,
      private readonly settingsSvc: SettingsServices,
      private readonly notify: NotifyComponent
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
   }

   async init(model: GenerarCartaPorteModel) {
      const response = await this.settingsSvc.get('carta_porte_defaults');
      const cartaDef: CartaPorteDefaults = response.data.data.rootElement;

      this.model = model;
      if (this.model.viajes && this.model.viajes.length) {
         this.selected = model.viajes[0];
      } else {
         this.selected = {
            cardinalidad: this.model.cardinalidad, 
            tipoGeneracion: this.model.tipoGeneracion,
            autotransporte: {
               aseguradora: cartaDef.aseguradora.name,
               numeroPoliza: cartaDef.aseguradora.poliza,
               configuracionVehicular: cartaDef.tipoCamion.name,
               configuracionVehicularCode: cartaDef.tipoCamion.code,
               numeroPermiso: cartaDef.tipoPermiso.noPermiso,
               tipoPermiso: cartaDef.tipoPermiso.name,
               tipoPermisoCode: cartaDef.tipoPermiso.code,
               modelo: "",
               placas: "",
               pesoBruto: 0
            }
         };
      }
      this.selected.autotransporte =
         this.selected.autotransporte ?? new DatoCartaPorteAutotransporte();

      this.vPesoBruto = this.selected.autotransporte.pesoBruto ?? 0;
      this.pesoBruto = new CurrencyHandler(
         this,
         (v, i) => {
            this.selected.autotransporte.pesoBruto = v;
         },
         10,
         2
      );

      this.selected.autotransporte.tipoPermiso = 
         this.selected.autotransporte.tipoPermiso ?? cartaDef.tipoPermiso.name;
      this.selected.autotransporte.tipoPermisoCode =
         this.selected.autotransporte.tipoPermisoCode ?? cartaDef.tipoPermiso.code;
      this.tipoPermiso = this.tipoPermiso ?? { 
         code: this.selected.autotransporte.tipoPermisoCode,
         name: this.selected.autotransporte.tipoPermiso
      };

      this.selected.autotransporte.numeroPermiso = 
         this.selected.autotransporte.numeroPermiso ?? cartaDef.tipoPermiso.noPermiso;

      this.selected.autotransporte.configuracionVehicular =
         this.selected.autotransporte.configuracionVehicular ?? cartaDef.tipoCamion.name;
      this.selected.autotransporte.configuracionVehicularCode =
         this.selected.autotransporte.configuracionVehicularCode ?? cartaDef.tipoCamion.code;
      this.configuracionVehicular = this.configuracionVehicular ?? {
         code: this.selected.autotransporte.configuracionVehicularCode,
         name: this.selected.autotransporte.configuracionVehicular
      };

      this.selected.autotransporte.aseguradora = 
         this.selected.autotransporte.aseguradora ?? cartaDef.aseguradora.name;
      
      this.selected.autotransporte.numeroPoliza = 
         this.selected.autotransporte.numeroPoliza ?? cartaDef.aseguradora.poliza;

      try {
         const res = await this.camionSvc.get(this.selected.camionId);
         if (res.status) {
            this.selected.autotransporte.placas = res.data.placas;
            this.selected.autotransporte.modelo = res.data.modelo;
         } else {
            this.notify.warning(res.message);
         }
      } catch (ex) {
         this.notify.error(ex);
      }
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      this.errors = {};
      let isValid = true;
      if (!this.tipoPermiso) {
         this.errors.tipoPermiso = "Debe seleccionar el tipo de permiso.";
         isValid = false;
      } else {
         this.selected.autotransporte.tipoPermiso =
            this.tipoPermiso.name;
         this.selected.autotransporte.tipoPermisoCode =
            this.tipoPermiso.code;
      }
      if (
         !this.selected.autotransporte.numeroPermiso ||
         this.selected.autotransporte.numeroPermiso == ""
      ) {
         this.errors.numeroPermiso = "Debe especificar el número de permiso.";
         isValid = false;
      }
      if (!this.configuracionVehicular) {
         this.errors.configuracionVehicular =
            "Debe seleccionar una configuración vehicular.";
         isValid = false;
      } else {
         this.selected.autotransporte.configuracionVehicular =
            this.configuracionVehicular.name;
         this.selected.autotransporte.configuracionVehicularCode =
            this.configuracionVehicular.code;
      }

      if (
         !CfvRegex.carta_porte_mercancia_autotransporte_anio_modelo.test(
            this.selected.autotransporte.modelo
         )
      ) {
         this.errors.modelo =
            "Debe especificar el modelo del vehículo, año en 4 digitos a partir del 1900.";
         isValid = false;
      }

      if (
         isNaN(this.selected.autotransporte.pesoBruto) ||
         this.selected.autotransporte.pesoBruto <= 0
      ) {
         this.errors.pesoBruto = "Debe especificar el peso bruto del vehículo.";
         isValid = false;
      }

      if (
         !this.selected.autotransporte.aseguradora ||
         this.selected.autotransporte.aseguradora == ""
      ) {
         this.errors.aseguradora = "Debe especificar la compañia de seguros.";
         isValid = false;
      }
      if (
         !this.selected.autotransporte.numeroPoliza ||
         this.selected.autotransporte.numeroPoliza == ""
      ) {
         this.errors.numeroPoliza = "Debe especificar el n° de póliza.";
         isValid = false;
      }
      if (
         !this.selected.autotransporte.placas ||
         this.selected.autotransporte.placas == ""
      ) {
         this.errors.placas =
            "No se han especificado las placas, revise la información";
         isValid = false;
      }

      return isValid;
   }

   next() {
      this.model.viajes = [ { ...this.selected } ];
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = "2";
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "s07-letter-figures";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
