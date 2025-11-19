import {
   PrintAction,
   PrintDocumentType,
   PrintItemRequest,
   PrinterServices,
} from "services/printer-services";
/* eslint-disable @typescript-eslint/no-explicit-any */
import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { BaseFlow } from "components/flow";
import { PageBase } from "components/page-base";
import { GenerarNotaCreditoModel } from "models/comprobantes";
import { ComprobantesServices } from "services/comprobantes-service";

const injections = [
   EventAggregator,
   ComprobantesServices,
   PrinterServices,
   DialogController,
];

@inject(...injections)
export class CrearNotaCredito extends PageBase {
   title = "Notas de crédito";
   flow: BaseFlow<GenerarNotaCreditoModel>;
   bcSteps = [
      { name: "type", title: "Información", icon: "map-signs" },
      { name: "edit", title: "Datos", icon: "edit" },
      { name: "ennd", title: "Terminar", icon: "flag-checkered" },
   ];

   constructor(
      ea: EventAggregator,
      private readonly receiptSvc: ComprobantesServices,
      private readonly printSvc: PrinterServices,
      private readonly dc: DialogController
   ) {
      super(ea, true);
   }

   activate(model: any) {
      this.initFlow(model);
   }

   initFlow(model: any) {
      this.flow = new BaseFlow<GenerarNotaCreditoModel>(this);
      this.flow.addParameter("comprobante", model);
      this.flow.currentStep = "home";
      this.flow.steps = ["home", "merma", "datos", "fin", "none"];
      this.flow.relSteps = {
         home: "type",
         merma: "edit",
         datos: "edit",
         fin: "ennd",
      };
   }

   async generar(modelo: GenerarNotaCreditoModel) {
      this.wait(
         true,
         "Generando nota de crédito",
         "Espere mientras se genera la nota de crédito"
      );
      try {
         const response = await this.receiptSvc.generarNotaCredito(modelo);
         if (!response.status) {
            this.notify("warning", response.message);
         } else {
            this.notify("success", response.message);
            await this.imprimir(response);

            this.confirm({
               confirmLabel: "Generación de Nota de Crédito",
               message: response.message,
               onCancel: false,
               onOk: () => {
                  this.dc.close(true);
               },
            });
         }
      } catch (error) {
         this.notify("alert", error);
      } finally {
         this.wait(false);
      }
   }

   async imprimir(response: any) {
      const items: PrintItemRequest[] = [
         {
            documentType: PrintDocumentType.CFDI_PDF,
            documentId: [response.data],
         },
      ];
      try {
         await this.printSvc.generate({
            action: PrintAction.Print,
            items,
         });
      } catch (error) {
         this.alert(`Impresión - ${error}`);
      }
      try {
         await this.printSvc.generate({
            action: PrintAction.Download,
            items,
         });
      } catch (error) {
         this.alert(`Descarga - ${error}`);
      }
   }

   attached() {
      super.attached();
      this.setBreadcrumbs({ steps: this.bcSteps, currentStep: "type" });
   }

   detached() {
      this.flow.dispose();
      this.clearBreadcrumbs();
   }
}
