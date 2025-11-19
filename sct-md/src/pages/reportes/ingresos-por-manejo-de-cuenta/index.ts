import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { Utilities } from "components/utilities";
import environment from "config/environment.json";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices
} from "services/printer-services";
import { IIngresosPorManejoDeCuentaRequest } from "services/reportes-services";
const textHelp = require("helps/ingresos-por-manejo-cuenta.md").default;

@autoinject
export class Index extends PageBase {
   title = "Ingresos por manejo de cuenta";

   model: IIngresosPorManejoDeCuentaRequest = {}

   constructor(
      ea:EventAggregator,
      private printSvc: PrinterServices
   ) {
      super(ea, false);
   }

   activate() {
      this.setHelp(textHelp);
   }

   deactivate() {
       this.clearHelp();
       super.deactivate();
   }

   async generar() {
      this.wait(
         true,
         "Generando reporte",
         "Espere mientras se genera el reporte"
      );
      try {

         if (!this.model.fecha_inicial) {
            this.notify("warning", 'Debe especificar la fecha desde');
            return;
         }

         if (!this.model.fecha_final) {
            this.notify("warning", 'Debe especificar la fecha hasta');
            return;
         }

         this.printSvc.generate({
            action: PrintAction.Download,
            items: [
               {
                  documentType: PrintDocumentType.IngresosPorManejoDeCuenta,
                  documentId: [
                     JSON.stringify(this.model),
                     Utilities.getCookie("token"),
                     environment.version,
                  ],
               },
            ],
         });
      } catch (error) {
         this.notify("alert", error);
      } finally {
         this.wait(false);
      }
   }
}