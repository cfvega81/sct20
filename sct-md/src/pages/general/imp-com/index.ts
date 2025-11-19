import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { PageBase } from "components/page-base";
import { Contable } from "models/settings";
import { SettingsServices } from "services/settings-services";
const textHelp = require("helps/imp-com.md").default;
const key = "contable";

@inject(EventAggregator, SettingsServices)
export class Index extends PageBase {
   info: Contable;

   constructor(ea: EventAggregator, private svc: SettingsServices) {
      super(ea);
      (async (_) => {
         await this.init();
      })();
   }

   async init() {
      this.info = new Contable({});
      this.wait(
         true,
         "Obteniendo información",
         "Espere mientras se obtiene los datos contables."
      );
      const data = await this.svc.get(key);
      if (data.status) {
         this.info = data.data.data.rootElement as Contable;
      }
      this.wait(false);
   }

   activate() {
      this.ea.publish("float-action", {
         showCancel: false,
         isActive: true,
         textOk: "Actualizar",
         ok: this.ok,
         canExecute: this.canSave,
         context: this,
      });
      this.ea.publish("show-help", { textHelp: textHelp });
   }

   deactivate() {
      this.ea.publish("float-action-destroy", {});
      this.ea.publish("destroy-help");
   }

   canSave(): boolean {
      return true;
   }

   async ok() {
      this.clearErrors();

      this.info = new Contable(this.info);

      this.wait(
         true,
         "Actualizando...",
         "Espere mientras se actualiza los datos contables."
      );
      const data = await this.svc.update(key, this.info);
      this.wait(false);

      if (data.status) {
         this.ea.publish("notify", {
            type: "success",
            message: "Datos contables actualizado.",
         });
         this.clearErrors();
      } else {
         this.setErrors(data);
      }
   }
}
