/* eslint-disable @typescript-eslint/no-var-requires */
import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { Router } from "aurelia-router";
import { PageBase } from "components/page-base";
import { FloatControlOptions } from "pages/helpers/float-control";
import { SettingsServices } from "services/settings-services";
import { SocioServices } from "services/socio-services";
import { Utilities } from "../../components/utilities";
import { Contable } from "../../models/settings";
const textHelp = require("helps/socios-add.md").default;

@inject(SocioServices, SettingsServices, Router, EventAggregator)
export class Add extends PageBase {
   info = {};
   versionCFDI: string;
   contable!: Contable;

   constructor(
      private svc: SocioServices,
      private settings: SettingsServices,
      private router: Router,
      ea: EventAggregator
   ) {
      super(ea, false);
      (async () => await this.obtenerContable())();
   }

   async activate() {
      const fo = new FloatControlOptions();
      fo.canExecute = this.canRegister;
      fo.showCancel = false;
      fo.isActive = true;
      fo.ok = this.register;
      fo.textOk = "Registrar socio";
      fo.context = this;
      this.setActions(fo);
      this.setHelp(textHelp);
   }

   async obtenerContable() {
      const res = await this.settings.get("contable");
      if (!res.status) {
         this.notify("warning", res.message);
         this.back();
         return null;
      }

      this.contable = res.data.data.rootElement;

      if (this.contable.versionComprobante) {
         this.versionCFDI = this.contable.versionComprobante;
      } else {
         this.notify(
            "warning",
            "No se ha configurado la versión del comprobante"
         );
      }
   }

   back() {
      setTimeout(() => {
         this.router.navigateToRoute("socios");
      }, 500);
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
      this.wait(
         true,
         "Registrando...",
         "Espere mientras se registra el socio."
      );

      const data = Utilities.normalizeObject(this.info, 'eMail', 'tokenCreate', 'lastTokenUpdate');

      const res = await this.svc.register(data);
      this.wait(false);
      if (res.status) {
         this.notify("success", "Socio registrado");
         this.router.navigateToRoute("socios");
      } else {
         this.setErrors(res);
      }
   }
}
