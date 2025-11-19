import { inject } from 'aurelia-dependency-injection';
import { Router } from 'aurelia-router';
import { PageBase } from 'components/page-base';
import { EventAggregator } from 'aurelia-event-aggregator';
import { FloatControlOptions } from 'pages/helpers/float-control';
import { PermisoServices } from 'services/permiso-services';
import { AuthServices } from 'services/auth-services';
import { Config, Configuration } from 'components/config';
const textHelp = require("helps/concesiones-add.md").default;

@inject(PermisoServices, Router, EventAggregator, AuthServices, Config)
export class Add extends PageBase {
   info: any = {};
   paths: Configuration;

   constructor(
      private svc: PermisoServices,
      private router: Router,
      ea: EventAggregator,
      private authSvc: AuthServices,
      cfg: Config) {
      super(ea);
      this.paths = cfg.getPaths();
   }

   activate() {
      var fo = new FloatControlOptions();
      fo.canExecute = this.canRegister;
      fo.showCancel = false;
      fo.isActive = true;
      fo.ok = this.register;
      fo.textOk = "Registrar concesión";
      fo.context = this;
      this.setActions(fo)
      this.setHelp(textHelp);
   }

   deactivate() {
      this.clearActions();
      this.clearHelp();
   }

   attached() {
      super.attached();
   }

   async register() {
      this.clearErrors();
      this.wait(true, "Registrando...", "Espere mientras se registra la concesión.");

      let message = `Se requiere la aprobación para el registro de la concesión: ${this.info.numero}`;

      const resauth = await this.authSvc.requestAuthorize({
         url: this.paths.apis.permiso.register,
         message
      })

      if (!resauth.status) {
         this.alert(resauth.message);
         return;
      }

      var res = await this.svc.register(this.info, resauth.data);
      this.wait(false);
      if (res.status) {
         this.notify("success", "Concesión registrada");
         this.router.navigateToRoute("concesiones");
      } else {
         this.setErrors(res);
      }
   }

   canRegister() {
      return true;
   }
}
