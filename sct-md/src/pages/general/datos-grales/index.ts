import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from 'aurelia-event-aggregator';
import { Router } from 'aurelia-router';
import { PageBase } from 'components/page-base';
import { SettingsServices } from 'services/settings-services';
const textHelp = require("helps/datos-grales.md").default;
const key = "generales";

@inject(EventAggregator, SettingsServices, Router)
export class Index extends PageBase {
   info = {};

   constructor(ea: EventAggregator, private settingsSvc: SettingsServices, private router: Router) {
      super(ea);
   }

   async activate() {
      this.ea.publish("float-action", {
         showCancel: false,
         isActive: true,
         textOk: "Actualizar",
         ok: this.ok,
         canExecute: this.canSave,
         context: this
      });
      this.ea.publish("show-help", { textHelp: textHelp });
      await this.init();
   }

   async init() {
      this.info = {};
      this.wait(true, "Obteniendo información", "Espere mientras se obtiene los datos generales.")
      const data = await this.settingsSvc.get(key);
      if (data.status) {
         setTimeout(() => {
            this.info = data.data.data.rootElement;
         }, 300);
      }
      this.wait(false);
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

      this.wait(true, 'Actualizando...', 'Espere mientras se actualiza los datos generales.')
      const data = await this.settingsSvc.update(key, this.info);
      this.wait(false);

      if (data.status) {
         this.ea.publish('notify', {
            type: 'success',
            message: 'Datos generales actualizado.'
         });
         this.router.navigateToRoute('settings');
         return;
      } else {
         this.setErrors(data);
      }
   }
}
