import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { PageBase } from "components/page-base";
import { AuthServices } from "services/auth-services";
import { ClienteServices } from "services/cliente-services";
import { SocioServices } from "services/socio-services";

@inject(
   EventAggregator,
   DialogController,
   DialogService,
   Config,
   ClienteServices,
   SocioServices,
   AuthServices
)
export class ChangeRfc extends PageBase {
   info: any;
   errors = [];
   cfg: Configuration;
   paths: Configuration;
   fn = {
      0: this.changeClienteRFC,
      1: this.changeSocioRFC,
   };
   url = {
      0: "",
      1: "",
   };
   tipo = 0;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private ds: DialogService,
      config: Config,
      private clienteSvc: ClienteServices,
      private socioSvc: SocioServices,
      private authSvc: AuthServices
   ) {
      super(ea, true);
      this.cfg = config.get();
      this.paths = config.getPaths();
      this.url[0] = this.paths.apis.cliente.changeRfc;
      this.url[1] = this.paths.apis.socio.changeRfc;
   }

   activate(model: any) {
      this.info = {};
      this.info.clienteId = model.clienteId;
      this.info.socioId = model.socioId;
      this.info.rfc = model.rfc;
      this.tipo = model.tipo;
   }

   async ok() {
      try {
         const model = {
            message: `Se solicita la autorización para el cambio del rfc ${this.info.rfc} por el rfc ${this.info.nuevoRfc}`,
            url: this.url[this.tipo],
         };
         const resAuth = await this.authSvc.requestAuthorize(model);

         if (!resAuth.status) {
            this.alert(resAuth.message);
            return;
         }

         const res = await this.fn[this.tipo].call(this, resAuth.data);
         if (!res.status) {
            this.notify("warning", res.message);
            if (res.data && res.data.errors) {
               this.errors = res.data.errors;
            }
            return;
         }

         this.notify("success", res.message);

         this.dc.ok();
      } catch (ex) {
         this.notify("alert", ex);
      }
   }

   private async changeClienteRFC(auth: number): Promise<any> {
      return await this.clienteSvc.changeRfc(
         this.info.clienteId,
         auth,
         this.info
      );
   }

   private async changeSocioRFC(auth: number): Promise<any> {
      return await this.socioSvc.changeRfc(this.info.socioId, auth, this.info);
   }

   get canOk(): boolean {
      return (
         this.info.nuevoRfc &&
         this.info.nuevoRfc.length &&
         this.info.confirmarRfc &&
         this.info.confirmarRfc.length &&
         this.info.nuevoRfc === this.info.confirmarRfc
      );
   }
}

export enum CambioRFC {
   Cliente = 0,
   Socio = 1,
   Socio_CURP = 2,
}
