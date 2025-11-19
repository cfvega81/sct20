import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { CfvRegex } from "components/cfv-regex";
import { PageBase } from "components/page-base";
import {
   CartaPorteDefaults,
   DatoCartaPorteFiguraTransporte,
} from "models/comprobantes";
import { SocioServices } from "services/socio-services";
import { SettingsServices } from "../../../../services/settings-services";

@autoinject
export class AddTransportFigure extends PageBase {
   title = "Agregar tipo de figura de transporte";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   model: DatoCartaPorteFiguraTransporte;
   errors: any = {};
   tipo: any;
   pais: any = { code: "MEX", name: "México" };
   estado: any = { code: "SIN", name: "Sinaloa", parent_code: "MEX" };

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private socioSvc: SocioServices,
      private readonly settingsSvc: SettingsServices
   ) {
      super(ea, true);
   }

   async activate(params) {
      const response = await this.settingsSvc.get("carta_porte_defaults");
      const cartaDef: CartaPorteDefaults = response.data.data.rootElement;

      this.model = params.model;
      try {
         const res = await this.socioSvc.get(params.id);
         if (!res.status) {
            this.warning(res.message);
            return;
         }
         this.model.nombre = res.data.razonSocial;
         this.model.rfc = res.data.rfc;
         this.model.codigoPostal = res.data.cp;
         this.model.tipo = this.model.tipo ?? cartaDef.tipoFigura.name;
         this.model.tipoCode = this.model.tipoCode ?? cartaDef.tipoFigura.code;
         this.tipo = this.tipo ?? {
            code: this.model.tipoCode,
            name: this.model.tipo
         };
      } catch (ex) {
         this.alert(ex);
      }
   }

   validate() {
      this.errors = {};
      let isValid = true;
      if (this.tipo == undefined) {
         this.errors.tipo = "Debe seleccionar el tipo de figura de transporte";
         isValid = false;
      } else {
         this.model.tipo = this.tipo.name;
         this.model.tipoCode = this.tipo.code;
      }
      if (!CfvRegex.rfc.test(this.model.rfc)) {
         this.errors.rfc = "Debe especificar un R.F.C válido";
         isValid = false;
      }
      if (this.pais == undefined) {
         this.errors.pais = "Debe seleccionar un país.";
         isValid = false;
      }
      if (this.estado == undefined) {
         this.errors.estado = "Debe seleccionar el estado.";
         isValid = false;
      }
      if (!this.model.numeroLicencia) {
         this.errors.numeroLicencia = "Debe especificar el n° de licencia.";
         isValid = false;
      }
      if (!this.model.nombre) {
         this.errors.nombre = "Debe especificar el nombre del chofer.";
         isValid = false;
      }
      if (!this.model.codigoPostal) {
         this.errors.codigoPostal = "Debe especificar el código postal.";
         isValid = false;
      }

      if (this.pais) {
         this.model.paisCode = this.pais.code;
         this.model.pais = this.pais.name;
      }
      if (this.estado) {
         this.model.estadoCode = this.estado.code;
         this.model.estado = this.estado.name;
      }
      return isValid;
   }

   ok() {
      if (!this.validate()) {
         this.warning("Uno o mas campos no cumplen con las validaciones");
         return;
      }
      this.dc.ok(this.model);
   }
}
