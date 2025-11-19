import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { Router } from "aurelia-router";
import { BaseFlow } from "components/flow";
import { PageBase } from "components/page-base";
import { GenerarComprobanteModel } from "models/comprobantes";
import { ComprobantesServices } from "services/comprobantes-service";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices,
} from "services/printer-services";

@inject(EventAggregator, ComprobantesServices, Router, PrinterServices)
export class Generate extends PageBase {
   title = "Facturas";
   flow: BaseFlow<GenerarComprobanteModel>;
   model: GenerarComprobanteModel;
   bcSteps = [
      { name: "type", title: "Objetivo", icon: "map-signs" },
      { name: "dimm", title: "Dimensión", icon: "cloudsmith", isBrand: true },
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
      this.model = new GenerarComprobanteModel();
      this.initFlow();
   }

   initFlow() {
      this.flow = new BaseFlow<GenerarComprobanteModel>(this);
      this.flow.currentStep = "home";
      this.flow.steps = [
         "home",
         "dimmCuota",
         "seleccionCliente",
         "seleccionSocio",
         "seleccionSocios",
         "seleccionCuotasSocio",
         "seleccionTipoFacturaViaje",
         "seleccionContrarecibosViaje",
         "seleccionModoFacturacionViaje",
         "datos",
         "verificar",
         "fin",
         "none",
      ];
      this.flow.relSteps = {
         home: "type",
         dimmCuota: "dimm",
         seleccionCliente: "sele",
         seleccionSocio: "sele",
         seleccionSocios: "sele",
         seleccionCuotasSocio: "sele",
         seleccionTipoFacturaViaje: "sele",
         seleccionContrarecibosViaje: "sele",
         seleccionModoFacturacionViaje: "sele",
         datos: "edit",
         verificar: "very",
         fin: "ennd",
      };
   }

   async generar(modelo: GenerarComprobanteModel) {
      this.wait(
         true,
         "Generando comprobante",
         "Espere mientras se genera el comprobante"
      );
      const res = await this.comprobanteSvc.generar(modelo);
      if (!res.status) this.notify("alert", res.message);
      else {
         try {
            await this.printerSvc.generate({
               action: PrintAction.Print,
               items: [
                  {
                     documentType: PrintDocumentType.CFDI_PRINT,
                     documentId: res.data,
                  },
               ],
            });
         } catch (error) {
            this.alert(`Impresion - ${error}`);
         }
         try {
            await this.printerSvc.generate({
               action: PrintAction.Download,
               items: [
                  {
                     documentType: PrintDocumentType.CFDI_PDF,
                     documentId: res.data,
                  },
               ],
            });
         } catch (error) {
            this.alert(`Descarga - ${error}`);
         }

         this.confirm({
            confirmLabel: "Generación de Comprobantes",
            message: res.message,
            onCancel: false,
            onOk: () => {
               this.router.navigateToRoute("facturas");
            },
         });
      }
      this.wait(false);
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
