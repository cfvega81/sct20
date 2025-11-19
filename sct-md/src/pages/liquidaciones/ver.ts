/* eslint-disable @typescript-eslint/no-this-alias */
import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { TipoPoliza } from "models/liquidaciones";
import { LiquidacionesServices } from "services/liquidaciones-services";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices,
   PrintRequest,
} from "services/printer-services";
import { CancelarLiquidacion } from "./cancelar-liquidacion";
import { GenerateComponent } from "./components/generate-component";
PLATFORM.moduleName("./cancelar-liquidacion");

@inject(
   EventAggregator,
   DialogController,
   LiquidacionesServices,
   PrinterServices,
   CancelarLiquidacion,
   GenerateComponent
)
export class Ver extends PageBase {
   title = "Ver información de liquidación";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   id: number;
   modelo: any;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private liquidacionesSvc: LiquidacionesServices,
      private printerSvc: PrinterServices,
      private cancelarLiquidacion: CancelarLiquidacion,
      private generateComponent: GenerateComponent
   ) {
      super(ea, true);
   }

   async activate(params, routeConfig, navigationInstruction) {
      this.id = params.liquidacionId;
      this.modelo = await this.liquidacionesSvc.get(this.id);
   }

   async imprimir() {
      const request: PrintRequest = {
         action: PrintAction.Print,
         items: [
            {
               documentId: [this.id],
               documentType: PrintDocumentType.Liquidaciones_Print,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async descargar() {
      const request: PrintRequest = {
         action: PrintAction.Download,
         items: [
            {
               documentId: [this.id],
               documentType: PrintDocumentType.Liquidaciones,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async cancelar() {
      const self = this;
      await this.cancelarLiquidacion.cancelar(this.modelo);
      self.dc.ok();
   }

   async generarTransfer() {
      await this.generateComponent.execute(
         this.modelo,
         TipoPoliza.Transferencia
      );
   }

   async generarCheque() {
      await this.generateComponent.execute(this.modelo, TipoPoliza.Cheque);
   }

   async entregar() { return; }
}
