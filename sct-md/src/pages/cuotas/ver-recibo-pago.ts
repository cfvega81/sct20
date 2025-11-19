import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { AuthorizationComponent } from "components/authorization-component";
import { Config, Configuration } from "components/config";
import { ImprimirDocumentosComponent } from "components/imprimir-documentos-component";
import { MotivoCancelacionComponent } from "components/motivo-cancelacion-component";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import {
   SelectionMode,
   TableECurrencyFormat,
   TableEDateFormat,
   TableEOptions,
   TableESumAgregate,
} from "resources/elements/table-e";
import { CuotaService } from "services/cuota-service";
import { PrintAction, PrintDocumentType } from "services/printer-services";

@inject(
   EventAggregator,
   Config,
   DialogController,
   ImprimirDocumentosComponent,
   CuotaService,
   AuthorizationComponent,
   MotivoCancelacionComponent
)
export class VerReciboPago extends PageBase {
   title: string = "Cuota pagada";
   okLabel: string = "Cerrar";
   tableId = "pago-cuotas";
   options: TableEOptions;
   info: any;
   items: any[] = [];
   paths: Configuration;

   constructor(
      ea: EventAggregator,
      config: Config,
      private dc: DialogController,
      private printSvc: ImprimirDocumentosComponent,
      private cuotaSvc: CuotaService,
      private auth: AuthorizationComponent,
      private motivoComponent: MotivoCancelacionComponent
   ) {
      super(ea, true);
      this.paths = config.getPaths();
   }

   attached(): void {}

   async activate(params, routeConfig, navigationInstruction) {
      this.info = params.info;
      await this.initialize();
   }

   async initialize() {
      const res = await this.cuotaSvc.pagadasSocio(this.info.idPago);
      if (!res.status) {
         this.alert(res.message);
         return;
      }
      this.items = res.data;
      this.options = {
         selectionMode: SelectionMode.Muchos_Renglones,
         columns: [
            {
               header: "Concesión",
               size: "col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1",
               property: "numero",
            },
            {
               header: "Cuota",
               size: "col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1",
               property: "folio",
            },
            {
               header: "Descripción",
               size: "col-5 col-sm-1 col-md-3_5 col-lg-3_5 col-xl-3_5 text-nowrap overflow-hidden",
               shake: true,
               property: "concepto",
            },
            {
               header: "Fecha",
               size: "col-1 col-sm-2 col-md-2 col-lg-2 col-xl-2 text-center",
               property: "fecha",
               render: TableEDateFormat,
               format: "DD-MM-YYYY",
            },
            {
               header: "Importe",
               size: "col-1 col-sm-1 col-md-2 col-lg-1_5 col-xl-1_5 text-right",
               property: "importe",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat,
            },
            {
               header: "Descuento",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "descuento",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat,
            },
            {
               header: "Pagado",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "pagado",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat,
            },
         ],
      };
   }

   deactivate(): void {}

   async imprimirRecibo() {
      try {
         await this.printSvc.imprimir({
            action: PrintAction.Print,
            items: [
               {
                  documentId: [this.info.idPago],
                  documentType: PrintDocumentType.Cuota,
               },
            ],
         });
      } catch (error) {
         this.alert(error);
      }
   }

   async descargarRecibo() {
      try {
         await this.printSvc.imprimir({
            action: PrintAction.Download,
            items: [
               {
                  documentId: [this.info.idPago],
                  documentType: PrintDocumentType.Cuota,
               },
            ],
         });
      } catch (error) {
         this.alert(error);
      }
   }

   async cancelarRecibo() {
      const motivo = await this.motivoComponent.execute({});
      if (motivo != null) {
         const self = this;
         await this.auth.requestAuthorize(
            this.paths.apis.cuota.cancelarPago,
            `Se requiere aprobación para la cancelación del recibo de pagos de cuota para el folio ${this.info.folio}-${this.info.serie}`,
            async (token) => {
               self.wait(
                  true,
                  "Cancelando recibo de cuotas",
                  "Espere mientras se cancelan el recibo de cuotas"
               );
               try {
                  const response = await this.cuotaSvc.cancelarPago(
                     {
                        idPago: this.info.idPago,
                        motivo: motivo.motivo,
                     },
                     token
                  );
                  if (response.status) {
                     this.notify("success", "Recibo de cuota cancelado");
                  } else {
                     this.notify("warning", response.message);
                  }
               } catch (ex) {
                  self.notify("alert", ex);
               } finally {
                  self.wait(false);
               }
            }
         );
      }
   }

   async cancelarCuotasPagadas() {
      const motivo = await this.motivoComponent.execute({});
      if (motivo != null) {
         const q = Enumerable.from(this.items).where((e) => e.selected);
         if (q.count() == this.items.length) {
            this.warning(
               "Se han seleccionado todas las cuotas, en este caso debe cancelar el recibo de pago de cuotas."
            );
            this.items.map((e) => {
               e.selected = false;
            });
            return;
         }

         const qMsg = q.select((e) => e.folio);
         const strMessage =
            qMsg.count() > 1
               ? qMsg.aggregate((a, b) => `${a}, ${b}`)
               : qMsg.first();
         const self = this;
         await this.auth.requestAuthorize(
            this.paths.apis.cuota.cancelarCuotasPagadas,
            `Se requiere la aprobación para cancelar los pagos de las cuotas ${strMessage}, correspondientes al recibo de pago de cuota ${this.info.folio}-${this.info.serie}.`,
            async (token) => {
               self.wait(
                  true,
                  "Cancelando cuotas pagadas",
                  "Espere mientras se cancelan las cuotas pagadas"
               );
               try {
                  const request = {
                     idPago: this.info.idPago,
                     motivo: motivo.motivo,
                     cuotas: q
                        .select((e) => {
                           return { cuotaId: e.cuotaId };
                        })
                        .toArray(),
                  };
                  const response = await this.cuotaSvc.cancelarCuotasPagadas(
                     request,
                     token
                  );
                  if (response.status) {
                     this.notify(
                        "success",
                        `Se ha cancelado los pagos de las cuotas especificadas y se ha generado el nuevo recibo de cuotas ${response.data}`
                     );
                     this.dc.ok();
                  } else {
                     this.notify("warning", response.message);
                  }
               } catch (ex) {
                  self.notify("alert", ex);
               } finally {
                  self.wait(false);
               }
            }
         );
      }
   }

   get puedeCancelarCuotasPagadas(): boolean {
      return Enumerable.from(this.items)
         .where((e) => e.selected)
         .any();
   }

   detached() {}
}
