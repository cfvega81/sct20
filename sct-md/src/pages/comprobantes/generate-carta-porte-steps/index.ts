import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { BaseFlow } from "components/flow";
import { PageBase } from "components/page-base";
import { GenerarCartaPorteModel } from "models/comprobantes";
import { ComprobantesServices } from "services/comprobantes-service";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices,
} from "services/printer-services";

@inject(EventAggregator, ComprobantesServices, Router, PrinterServices)
export class Index extends PageBase {
   flow: BaseFlow<GenerarCartaPorteModel>;
   model: GenerarCartaPorteModel;
   bcSteps = [
      { name: "type", title: "Objetivo", icon: "map-signs" },
      { name: "sele", title: "Selección", icon: "question-circle" },
      { name: "edit", title: "Datos", icon: "edit" },
      { name: "very", title: "Verificación", icon: "tasks" },
      { name: "ennd", title: "Terminar", icon: "flag-checkered" },
   ];

   constructor(
      ea: EventAggregator,
      private comprobanteSvc: ComprobantesServices,
      private router: Router,
      private printerSvc: PrinterServices
   ) {
      super(ea, false);
      this.model = new GenerarCartaPorteModel();
      this.initFlow();
   }

   initFlow() {
      this.flow = new BaseFlow<GenerarCartaPorteModel>(this);
      this.flow.currentStep = "start";
      this.flow.steps = [
         "start",
         "s01-selection-customer",
         "s01-selection-d-cardinality",
         "s01-selection-type",
         "s02-selection-travel",
         "s02-selection-travels",
         "s02-data-travel",
         "s02-data-travels",
         "s03-cfdi-data",
         "s04-letter-locations",
         "s05-letter-merchandise",
         "s06-letter-transport",
         "s07-letter-figures",
         "end",
      ];
      this.flow.relSteps = {
         start: "type",
         "s01-selection-customer": "sele",
         "s01-selection-d-cardinality": "sele",
         "s01-selection-type": "sele",
         "s02-selection-travel": "sele",
         "s02-selection-travels": "sele",
         "s02-data-travel": "edit",
         "s02-data-travels": "edit",
         "s03-cfdi-data": "edit",
         "s04-letter-locations": "edit",
         "s05-letter-merchandise": "edit",
         "s06-letter-transport": "edit",
         "s07-letter-figures": "edit",
         end: "ennd",
      };
   }

   attached(): void {
      super.attached();
      this.setBreadcrumbs({ steps: this.bcSteps, currentStep: "type" });
   }

   detached() {
      this.flow.dispose();
      this.clearBreadcrumbs();
   }

   async generar(model: GenerarCartaPorteModel) {
      this.wait(
         true,
         "Generando comprobante de ingreso con carta porte",
         "Espere mientras se genera el comprobante de ingreso con carta porte."
      );
      try {
         const res = await this.comprobanteSvc.generarCartaPorte(model);
         if (!res.status) {
            this.warning(res.message);
            return;
         }

         try {
            await this.printerSvc.generate({
               action: PrintAction.Print,
               items: [
                  {
                     documentType: PrintDocumentType.CFDI_PRINT,
                     documentId: [...res.data],
                  },
               ],
            });
         } catch (error) {
            this.alert(`Impresión - ${error}`);
         }
         try {
            await this.printerSvc.generate({
               action: PrintAction.Compress,
               items: [
                  {
                     documentType: PrintDocumentType.CFDI_PDF,
                     documentId: [...res.data],
                  },
               ],
            });
         } catch (error) {
            this.alert(`Impresión - ${error}`);
         }

         this.confirm({
            confirmLabel: "Generación de Comprobantes",
            message: res.message,
            onCancel: false,
            onOk: () => {
               this.router.navigateToRoute("facturas");
            },
         });
      } catch (ex) {
         this.alert(ex);
      } finally {
         this.wait(false);
      }
   }
}
