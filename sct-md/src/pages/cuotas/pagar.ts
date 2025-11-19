import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM, inject } from "aurelia-framework";
import { AuthorizationComponent } from "components/authorization-component";
import { Config, Configuration } from "components/config";
import { ImprimirDocumentosComponent } from "components/imprimir-documentos-component";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import { DatosComprobante } from "models/comprobantes";
import { CuotaPorPagarModel } from "models/cuotas";
import {
   SelectionMode,
   TableECurrencyFormat,
   TableEDateFormat,
   TableEOptions,
   TableESumAgregate,
} from "resources/elements/table-e";
import { CuotaService } from "services/cuota-service";
import { PrintAction, PrintDocumentType } from "services/printer-services";
import { Host } from "./pagar-steps/host";
PLATFORM.moduleName("./pagar-steps/host");

@inject(
   EventAggregator,
   DialogController,
   CuotaService,
   AuthorizationComponent,
   Config,
   ImprimirDocumentosComponent,
   DialogService
)
export class Pagar extends PageBase {
   tableId = "pago-cuotas";
   options: TableEOptions;
   items: Array<CuotaPorPagarModel>;
   info: any;
   paths: Configuration;
   requiereComprobante: boolean = false;
   datosComprobante: DatosComprobante;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private svc: CuotaService,
      private authComponent: AuthorizationComponent,
      config: Config,
      private printerSvc: ImprimirDocumentosComponent,
      private ds: DialogService
   ) {
      super(ea, true);
      this.paths = config.getPaths();
   }

   activate(data) {
      this.info = data.info;
      (async () => {
         await this.init();
      })();
   }

   async init() {
      let res = await this.svc.porPagarSocio(this.info.socioId);
      if (res.status == 1) {
         this.items = res.data.map((e) => CuotaPorPagarModel.map(e));
      }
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
               header: "Pagado",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "pagado",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat,
            },
            {
               header: "Descuento",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "descuento",
               canEdit: true,
               agregate: TableESumAgregate,
               render: TableECurrencyFormat,
            },
         ],
      };
   }

   selectAll() {
      this.setAll(true);
   }

   selectNone() {
      this.setAll(false);
   }

   setAll(value: boolean) {
      this.items.forEach((item) => {
         item["selected"] = value;
      });
   }

   payAll() {
      this.selectAll();
   }

   payNone() {
      this.items.forEach((item) => {
         item.porPagar = 0;
         item.descuento = 0;
      });
      this.selectNone();
   }

   async ok() {
      const query = Enumerable.from(this.items).where(
         (item: CuotaPorPagarModel, ndx: number) => item["selected"]
      );

      if (!query.any()) {
         this.notify(
            "warning",
            "Debe seleccionar por lo menos una cuota para pagar."
         );
         return;
      }

      if (this.requiereComprobante) {
         const page = await this.ds
            .open({ viewModel: Host, model: {}, lock: true })
            .whenClosed();
         if (page.wasCancelled) {
            this.warning(
               "Debe especificar los parametros para generación de comprobantes"
            );
            return;
         }
         this.datosComprobante = page.output;
      }

      this.wait(true, "Pagando cuotas", "Espere mientras se pagan las cuotas");
      try {
         let isFinish = false;
         let reciboId = undefined;

         let items = query
            .select((item: CuotaPorPagarModel, ndx: number) => {
               item.porPagar = item.importe - item.pagado - item.descuento;
               return item;
            })
            .toArray();

         let q = Enumerable.from(this.items).where(
            (item) => item.descuento > 0
         );
         if (q.any()) {
            let message =
               "Se requiere aprobación de los siguientes descuentos aplicados:";
            const q2 = q.select(
               (e: any) => `Cuota = ${e.folio} por ${e.descuento}`
            );
            message +=
               q2.count() > 1
                  ? q2.aggregate((a, b) => `${a}, ${b}`)
                  : q2.first();
            var self = this;
            await this.authComponent.requestAuthorize(
               this.paths.apis.cuota.pagar,
               message,
               async (token) => {
                  [isFinish, reciboId] = await self.pagar(items, token);
               }
            );
         } else {
            [isFinish, reciboId] = await this.pagar(items);
         }

         if (isFinish) {
            this.wait(false);
            try {
               await this.printerSvc.imprimir({
                  action: PrintAction.Print,
                  items: [
                     {
                        documentId: [reciboId],
                        documentType: PrintDocumentType.Cuota,
                     },
                  ],
               });
            } catch (error) {
               this.alert(`Impresión - ${error}`);
            }
            try {
               await this.printerSvc.imprimir({
                  action: PrintAction.Download,
                  items: [
                     {
                        documentId: [reciboId],
                        documentType: PrintDocumentType.Cuota,
                     },
                  ],
               });
            } catch (error) {
               this.alert(`Descarga - ${error}`);
            }
            this.dc.ok();
         }
      } catch (error) {
         this.alert(error);
      } finally {
         this.wait(false);
      }
   }

   async pagar(
      items: CuotaPorPagarModel[],
      token = undefined
   ): Promise<[boolean, any]> {
      return new Promise<[boolean, any]>(async (resolve, reject) => {
         const res = await this.svc.pagar(
            {
               datosComprobante: this.datosComprobante,
               facturable: this.requiereComprobante,
               cuotas: items,
            },
            token
         );
         if (res.status) {
            this.notify("success", "Cuotas pagadas");
            return resolve([true, res.data]);
         } else {
            this.notify("warning", res.message);
         }
         return resolve([false, -1]);
      });
   }

   attached() {}
}
