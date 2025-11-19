import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { Router } from "aurelia-router";
import { PageBase } from "components/page-base";
import { FloatControlOptions } from "pages/helpers/float-control";
import { ClienteServices } from "services/cliente-services";
import { Utilities } from "../../components/utilities";
import { Contable } from "../../models/settings";
import { SettingsServices } from "../../services/settings-services";

@inject(EventAggregator, ClienteServices, SettingsServices, Router)
export class Add extends PageBase {
   info = {};
   versionCFDI: string;
   contable!: Contable;

   constructor(
      ea: EventAggregator,
      private clienteSvc: ClienteServices,
      private settings: SettingsServices,
      private router: Router
   ) {
      super(ea, false);
      (async () => await this.obtenerContable())();
   }

   activate() {
      const fo = new FloatControlOptions();
      fo.canExecute = this.canRegister;
      fo.showCancel = false;
      fo.isActive = true;
      fo.ok = this.register;
      fo.textOk = "Registrar cliente";
      fo.context = this;
      this.setActions(fo);
   }

   async obtenerContable() {
      const res = await this.settings.get("contable");
      if (!res.status) {
         this.notify("warning", res.message);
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

   deactivate() {
      this.clearActions();
   }

   canRegister() {
      return true;
   }

   async register() {
      try {
         this.wait(
            true,
            "Registro de clientes",
            "Espere mientras se hace el registro de clientes."
         );
         const data = Utilities.normalizeObject(this.info, 'eMail', 'tokenCreate', 'lastTokenUpdate');
         
         const res = await this.clienteSvc.register(data);
         this.notify(res.status ? "success" : "warning", res.message);
         if (res.status) {
            this.router.navigate("clientes");
         }
      } catch (ex) {
         this.notify("alert", ex);
      }
      this.wait(false);
   }
}
