import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { PageBase } from "components/page-base";
import { AuthServices } from "services/auth-services";
import { SocioServices } from "services/socio-services";

@inject(EventAggregator, DialogController, Config, SocioServices, AuthServices)
export class ChangeCurp extends PageBase {
   info: any;
   errors = [];
   cfg: Configuration;
   paths: Configuration;
   url = "";

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      config: Config,
      private socioSvc: SocioServices,
      private authSvc: AuthServices
   ) {
      super(ea, true);
      this.cfg = config.get();
      this.paths = config.getPaths();
      this.url = this.paths.apis.socio.changeCurp;
   }

   activate(model: any) {
      this.info = {};
      this.info.socioId = model.socioId;
      this.info.curp = model.curp;
   }

   async ok() {
      try {
         const model = {
            message: `Se solicita la autorización para el cambio del curp ${this.info.curp} por el Curp ${this.info.nuevoCurp}`,
            url: this.url,
         };
         const resAuth = await this.authSvc.requestAuthorize(model);

         if (!resAuth.status) {
            this.alert(resAuth.message);
            return;
         }

         const res = await this.socioSvc.changeCurp(
            this.info.socioId,
            resAuth.data,
            this.info
         );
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

   get canOk(): boolean {
      return (
         this.info.nuevoCurp &&
         this.info.nuevoCurp.length &&
         this.info.confirmarCurp &&
         this.info.confirmarCurp.length &&
         this.info.nuevoCurp === this.info.confirmarCurp
      );
   }
}
