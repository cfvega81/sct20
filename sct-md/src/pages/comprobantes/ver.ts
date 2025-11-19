import { inject } from "aurelia-dependency-injection";
import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM } from "aurelia-framework";
import { AuthorizationComponent } from "components/authorization-component";
import { Config, Configuration } from "components/config";
import { MotivoCancelacionComponent } from "components/motivo-cancelacion-component";
import { NotifyComponent } from "components/notify-component";
import { PageBase } from "components/page-base";
import { CancelarComprobanteModel } from "models/comprobantes";
import { CrearNotaCreditoService } from "pages/comprobantes/nota-credito/crear-nota-credito-service";
import { ComprobantesServices } from "services/comprobantes-service";
import {
   PrintAction,
   PrintDocumentType,
   PrintRequest,
   PrinterServices,
} from "services/printer-services";
import { VerPagos } from "./ver-pagos";
PLATFORM.moduleName("./ver-pagos");

@inject(
   EventAggregator,
   Config,
   DialogController,
   DialogService,
   ComprobantesServices,
   PrinterServices,
   NotifyComponent,
   MotivoCancelacionComponent,
   AuthorizationComponent,
   CrearNotaCreditoService
)
export class Ver extends PageBase {
   info: any;
   cfg: Configuration;
   paths: Configuration;

   constructor(
      ea: EventAggregator,
      config: Config,
      private readonly dc: DialogController,
      private readonly ds: DialogService,
      private readonly comprobanteSvc: ComprobantesServices,
      private readonly printerSvc: PrinterServices,
      private readonly notifyComponent: NotifyComponent,
      private readonly motivoComponent: MotivoCancelacionComponent,
      private readonly authComponent: AuthorizationComponent,
      private readonly ncComponent: CrearNotaCreditoService
   ) {
      super(ea, true);
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   async activate(model: any) {
      try {
         const res = await this.comprobanteSvc.getDetail(model);
         if (!res.status) {
            this.notify("warning", res.message);
            this.dc.cancel();
            return;
         }
         this.info = res.data;
         this.info.viajes = this.info.viajes.map((e) => {
            e.contrareciboViaje.detalle = e.contrareciboViajeDetalle;
            return e;
         });
      } catch (ex) {
         this.notify("alert", ex);
         this.dc.cancel();
      }
   }

   async imprimir() {
      const request: PrintRequest = {
         action: PrintAction.Print,
         items: [
            {
               documentId: [this.info.comprobante.uUID],
               documentType: PrintDocumentType.CFDI_PRINT,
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
               documentId: [this.info.comprobante.uUID],
               documentType: PrintDocumentType.CFDI_PDF,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async enviar() {
      const response = await this.comprobanteSvc.send([
         this.info.comprobante.uUID,
      ]);
      this.notify(response.status ? "success" : "alert", response.message);
   }

   async ok() {
      this.dc.ok();
   }

   async cancelar() {
      this.notifyComponent.confirm(
         "Estas a punto de cancelar el comprobante",
         "¿Deseas continuar?",
         async () => {
            try {
               const motivo = await this.motivoComponent.execute({
                  mostrarMotivoComprobante: true,
               });

               if (motivo == null) {
                  return;
               }

               this.wait(
                  true,
                  "Cancelación de comprobante",
                  "Espere mientras se cancela el comprobante."
               );

               const url = this.paths.apis.comprobantes.cancel;
               const message = `Se autoriza la cancelación de los siguientes comprobantes: ${this.info.comprobante.uUID}`;

               await this.authComponent.requestAuthorize(
                  url,
                  message,
                  async (token) => {
                     const request = new CancelarComprobanteModel();
                     request.detalle = [];
                     request.detalle.push({
                        uuid: this.info.comprobante.uUID,
                        folio: `${this.info.comprobante.folio}-${this.info.comprobante.serie}`,
                        razonSocial: this.info.cFDI.receptor.nombre,
                        rfc: this.info.cFDI.receptor.rfc,
                     });
                     request.motivo = motivo.motivo;
                     request.motivoCancelacion = motivo.motivoComprobante;

                     const res = await this.comprobanteSvc.cancelar({
                        token,
                        request,
                     });

                     if (!res.status) {
                        this.notify("warning", res.message);
                        return;
                     }

                     this.notify("success", res.message);
                     this.dc.ok();
                  }
               );
            } catch (error) {
               this.notify("alert", error);
            } finally {
               this.wait(false);
            }
         }
      );
   }

   async verPagos() {
      const win = await this.ds
         .open({
            viewModel: VerPagos,
            model: this.info.comprobante.uUID,
            lock: true,
         })
         .whenClosed();
   }

   async notaCredito() {
      const response = await this.ncComponent.execute(this.info);
      console.log(response);
   }

   get canCancel(): boolean {
      const info = this.info;
      return (
         (info.comprobante.metodoPago === "PUE" ||
            (info.comprobante.metodoPago !== "PUE" &&
               info.pago.estatus !== 1)) &&
         info.comprobante.estatus === 1
      );
   }

   get canCreateNC(): boolean {
      return true;
   }
}
