import { HttpClient, json } from "aurelia-fetch-client";
import { inject } from "aurelia-framework";
import { Config } from "components/config";
import { NotifyComponent } from "components/notify-component";
import { BaseService } from "./base-service";

@inject(HttpClient, Config, NotifyComponent)
export class PrinterServices extends BaseService {
   service: any;

   constructor(
      httpClient: HttpClient,
      config: Config,
      private notify: NotifyComponent
   ) {
      const c = config.get();
      super(httpClient, c, c.apis.camion.getPaginated);
   }

   generate(request: PrintRequest): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         const isPrinter = request.action == PrintAction.Print;
         const urlPrinter = isPrinter
            ? this.cfg.apis.printer.print
            : this.cfg.apis.printer.generate;
         this.httpClient
            .post(urlPrinter, json(request), { cache: "no-cache" })
            .then(async (response) => {
               return response.json();
            })
            .then((data: any) => {
               if (request.action === PrintAction.Print) {
                  if (data.status) this.notify.success(data.message);
                  else this.notify.warning(data.message);
               } else if (data.status) {
                  this.processDocuments(data.data);
               }
               return resolve({
                  status: data.status,
                  message: data.message,
               });
            })
            .catch((error) => {
               reject(error);
            });
      });
   }

   settings(resolve, reject) {
      const url = this.cfg.apis.printer.settings;
      try {
         this.httpClient
            .get(url)
            .then((response) => response.json())
            .then((response) => resolve(response))
            .catch((reason) => reject(reason));
      } catch (error) {
         reject(error);
      }
   }

   hostname(resolve, reject) {
      const url = this.cfg.apis.printer.hostname;
      try {
         this.httpClient
            .get(url)
            .then((response) => response.json())
            .then((response) => resolve(response))
            .catch((reason) => reject(reason));
      } catch (error) {
         reject(error);
      }
   }

   cancel() {
      const pendingRequest = this.httpClient["pendingRequests"];
      if (pendingRequest) {
         pendingRequest.forEach((req) => {
            req.abort();
         });
      }
   }

   private processDocuments(data: any) {
      data.items.forEach((item) => {
         switch (data.action) {
            case PrintAction.Download:
            case PrintAction.Compress:
               this.showFile(item.buffer, item.name, {
                  contentType: item.contentType,
               });
               break;
            case PrintAction.Print:
               this.showPrint(item.buffer, { contentType: item.contentType });
               break;
         }
      });
   }

   async showFile(buffer, fileName, options) {
      const base64 = await fetch(`data:${options.type};base64,${buffer}`);
      const blob = await base64.blob();
      const newBlob = new Blob([blob], options);
      const data = window.URL.createObjectURL(newBlob);
      const link = document.createElement("a");
      link.href = data;
      link.download = fileName;
      link.click();
      setTimeout(() => {
         window.URL.revokeObjectURL(data);
      }, 100);
   }

   async showPrint(buffer, options) {
      const base64 = await fetch(`data:${options.type};base64,${buffer}`);
      const blob = await base64.blob();
      const newBlob = new Blob([blob], options);
      const data = window.URL.createObjectURL(newBlob);
      const iframe = document.createElement("iframe");
      iframe.style.visibility = "hidden";
      iframe.src = data;
      const subscription = setTimeout((_) => {
         iframe.remove();
      }, 120000);
      iframe.contentWindow.onafterprint = () => {
         clearTimeout(subscription);
         iframe.remove();
      };
      document.body.appendChild(iframe);
      iframe.contentWindow.focus();
      iframe.contentWindow.print();
   }
}

export class PrintRequest {
   action: PrintAction;
   items: PrintItemRequest[];
}

export class PrintItemRequest {
   documentType: PrintDocumentType;
   documentId: any[];
}

export enum PrintAction {
   Print = 1,
   Download = 2,
   Compress = 3,
}

export enum PrintDocumentType {
   Contrarecibo = 1,
   OrdenTrabajo = 2,
   CFDI = 3,
   CFDI_PDF = 4,
   CFDI_PRINT = 5,
   CartaCoordinado = 6,
   Cuota = 7,
   CFDI_Pago = 8,
   CFDI_Pago_Print = 12,
   Liquidaciones = 9,
   Liquidaciones_Print = 10,
   RelacionCuotasNoPagadas = 11,
   IngresosPorManejoDeCuenta = 13,
}
