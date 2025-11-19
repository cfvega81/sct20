import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { PageBase } from "components/page-base";
import { PrinterServices } from "services/printer-services";
import { SettingsServices } from "services/settings-services";

@inject(EventAggregator, SettingsServices, PrinterServices, Router)
export class Index extends PageBase {
   info: any = {};
   hostname: string;
   key: string;
   installedPrinters: string[] = [];

   constructor(
      ea: EventAggregator,
      private settingsSvc: SettingsServices,
      private printSvc: PrinterServices,
      private router: Router
   ) {
      super(ea);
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
   }

   attached(): void {
      this.wait(
         true,
         "Obteniendo información",
         "Espere mientras se obtiene la configuración de impresión."
      );

      this.settings().then((response) => {
         if (response) {
            this.init();
         }
      });

      setTimeout(() => {
         this.wait(false);
      }, 300);
   }

   init() {
      const employee = window["_self"]["_emp"];
      this.key = `print-settings-${employee.userId
         .toString()
         .padStart(4, "0")}-${this.hostname}`;
      this.settingsSvc
         .get(this.key)
         .then((data) => {
            if (data.status) {
               setTimeout(() => {
                  this.info = data.data.data.rootElement;
                  this.info.hostname = this.hostname;
               }, 300);
            } else {
               this.warning(data.message);
            }
         })
         .catch((error) => {
            this.alert(error);
         });
   }

   settings(): Promise<boolean> {
      return new Promise<boolean>((resolveM) => {
         this.printSvc.settings(
            (response) => {
               if (response.status) {
                  this.hostname = response.data.hostname;
                  this.info.hostname = this.hostname;
                  this.installedPrinters = response.data.printers;
                  resolveM(true);
               } else {
                  this.warning(response.message);
                  resolveM(false);
               }
            },
            (error) => {
               this.alert(error);
            }
         );
      });
   }

   deactivate() {
      this.ea.publish("float-action-destroy", {});
   }

   canSave(): boolean {
      return true;
   }

   async ok() {
      this.clearErrors();

      this.wait(
         true,
         "Actualizando...",
         "Espere mientras se actualiza la configuración de impresión."
      );
      const data = await this.settingsSvc.update(this.key, this.info);
      this.wait(false);

      if (data.status) {
         this.ea.publish("notify", {
            type: "success",
            message: "Configuración de impresión actualizada.",
         });
         this.router.navigateToRoute("settings");
         return;
      } else {
         this.setErrors(data);
      }
   }
}
