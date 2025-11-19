import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { AuthorizationComponent } from "components/authorization-component";
import { Config, Configuration } from "components/config";
import { MotivoCancelacionComponent } from "components/motivo-cancelacion-component";
import { NotifyComponent } from "components/notify-component";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import { CancelarComprobanteModel } from "models/comprobantes";
import {
   SelectionMode,
   TableECurrencyFormat,
   TableEDateFormat,
   TableEOptions,
} from "resources/elements/table-e";
import { ComprobantesServices } from "services/comprobantes-service";
import {
   PrintAction,
   PrintDocumentType,
   PrintRequest,
   PrinterServices,
} from "services/printer-services";

@inject(
   EventAggregator,
   DialogController,
   ComprobantesServices,
   Config,
   PrinterServices,
   NotifyComponent,
   MotivoCancelacionComponent,
   AuthorizationComponent,
   Config
)
export class VerPagos extends PageBase {
   cfg: Configuration;
   readonly title = "Pagos del comprobante";
   readonly okLabel = "Aceptar";
   readonly cancelLabel = "Cerrar";
   uuid: string;
   comprobante: any;
   options: TableEOptions;
   items: Array<any>;
   paths: Configuration;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private comprobanteSvc: ComprobantesServices,
      config: Config,
      private printerSvc: PrinterServices,
      private notifyComponent: NotifyComponent,
      private motivoComponent: MotivoCancelacionComponent,
      private authComponent: AuthorizationComponent
   ) {
      super(ea, true);
      this.cfg = config.get();
      this.paths = config.getPaths();
   }

   async activate(params, routeConfig, navigationInstruction) {
      this.uuid = params;
      await this.initTable();
   }

   async initTable() {
      const res = await this.comprobanteSvc.getPays(this.uuid);
      if (!res.status) {
         this.alert(res.message);
         return;
      }
      this.comprobante = res.data;
      this.items = this.comprobante.pagos;
      this.options = {
         selectionMode: SelectionMode.Un_Renglon,
         columns: [
            {
               header: "ID",
               size: "col-3 text-center",
               property: "uUID",
            },
            {
               header: "Folio",
               size: "col-1 text-center",
               property: "folioPago",
               render: (v, c, i) => `${i.folioPago}-${i.seriePago}`,
            },
            {
               header: "Fecha",
               size: "col-1 text-center",
               property: "fecha",
               render: TableEDateFormat,
            },
            {
               header: "Referencia",
               size: "col-2",
               property: "referencia",
            },
            {
               header: "#",
               size: "col-1 text-center",
               property: "parcialidad",
            },
            {
               header: "Sub-Total",
               size: "col-1 text-right",
               property: "subTotal",
               render: TableECurrencyFormat,
            },
            {
               header: "Traslados",
               size: "col-1 text-right",
               property: "traslados",
               render: TableECurrencyFormat,
            },
            {
               header: "Retenciones",
               size: "col-1 text-right",
               property: "retenciones",
               render: TableECurrencyFormat,
            },
            {
               header: "Total",
               size: "col-1 text-right",
               property: "total",
               render: TableECurrencyFormat,
            },
         ],
      };
   }

   deactivate(): void {
      this.uuid = undefined;
   }

   async imprimir() {
      const uuids = Enumerable.from(this.items)
         .where((e) => e.selected)
         .select((e) => e.uUID)
         .toArray();
      const request: PrintRequest = {
         action: PrintAction.Print,
         items: [
            {
               documentId: uuids,
               documentType: PrintDocumentType.CFDI_Pago_Print,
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
      const uuids = Enumerable.from(this.items)
         .where((e) => e.selected)
         .select((e) => e.uUID)
         .toArray();
      const request: PrintRequest = {
         action: PrintAction.Download,
         items: [
            {
               documentId: uuids,
               documentType: PrintDocumentType.CFDI_Pago,
            },
         ],
      };
      try {
         await this.printerSvc.generate(request);
      } catch (error) {
         this.alert(error);
      }
   }

   async enviar() {}

   async cancelar() {
      const q = Enumerable.from(this.items).where((e) => e.selected);
      if (!q.any()) {
         this.notifyComponent.warning(
            "Debe seleccionar el comprobante de pago a cancelar"
         );
         return;
      }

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

               const info = q.firstOrDefault();

               const url = this.paths.apis.comprobantes.cancelPays;
               const message = `Se autoriza la cancelación de los siguientes comprobantes: ${info.uUID}`;

               await this.authComponent.requestAuthorize(
                  url,
                  message,
                  async (token) => {
                     const request = new CancelarComprobanteModel();
                     request.detalle = [];
                     request.detalle.push(info.comprobante);
                     request.motivo = motivo.motivo;
                     request.motivoCancelacion = motivo.motivoComprobante;

                     const res = await this.comprobanteSvc.cancelarPago({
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
}
