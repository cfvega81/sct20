import { inject } from "aurelia-dependency-injection";
import { Router } from 'aurelia-router';
import { EventAggregator } from "aurelia-event-aggregator";
import { PageBase } from "components/page-base";
import { FloatControlOptions } from "pages/helpers/float-control";
import { CamionServices } from "services/camion-services";
const textHelp = require("helps/camiones-add.md").default;

@inject(CamionServices, Router, EventAggregator)
export class Add extends PageBase {
   info = {};

   constructor(private svc: CamionServices, private router: Router, ea: EventAggregator) {
      super(ea);
   }

   activate() {
      var fo = new FloatControlOptions();
      fo.canExecute = this.canRegister;
      fo.showCancel = false;
      fo.isActive = true;
      fo.ok = this.register;
      fo.textOk = "Registrar camión";
      fo.context = this;
      this.setActions(fo)
      this.setHelp(textHelp);
   }

   deactivate() {
      this.clearActions();
      this.clearHelp();
   }

   canRegister() {
      return true;
   }

   async register() {
      this.clearErrors();
      this.wait(true, "Registrando...", "Espere mientras se registra el camión.")
      var res = await this.svc.register(this.info);
      this.wait(false);
      if (res.status) {
         this.notify("success", "Camión registrado");
         this.router.navigateToRoute("camiones");
      } else {
         this.setErrors(res);
      }
   }
}
