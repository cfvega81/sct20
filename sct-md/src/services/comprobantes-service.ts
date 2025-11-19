/* eslint-disable @typescript-eslint/no-var-requires */
/* eslint-disable @typescript-eslint/no-this-alias */
/* eslint-disable @typescript-eslint/no-explicit-any */
import { HttpClient, json } from "aurelia-fetch-client";
import { autoinject } from "aurelia-framework";
import { Config } from "components/config";
import { PaginatedRequest } from "resources/elements/select-e";
import { BaseService } from "services/base-service";
import { GenerarNotaCreditoModel } from "../models/comprobantes";
const $ = require("jquery");

@autoinject
export class ComprobantesServices extends BaseService {
   constructor(httpClient: HttpClient, config: Config) {
      const c = config.get();
      super(httpClient, c, c.apis.comprobantes.getPaginated);
   }

   send(uuids: any): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.comprobantes.send, json(uuids))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   generarCartaPorte(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(
               self.cfg.apis.comprobantes.generateConsignmentNote,
               json(model)
            )
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   generar(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.generate, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async generarNotaCredito(model: GenerarNotaCreditoModel): Promise<any> {
      const response = await this.httpClient
         .post(this.cfg.apis.comprobantes.generateCreditNote, json(model))
         .then((response) => response.json())
         .then(this.handleError);

      return response;
   }

   getDetail(uuid: string): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.getDetail.replace(":uuid", uuid))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   cancelar(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         self.httpClient
            .post(self.cfg.apis.comprobantes.cancel, json(model.request), {
               headers,
            })
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   retryCancel(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.retryCancel.replace(':uuid', model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   export(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         async () => {
            const headers = $.extend({}, this.httpClient.defaults.headers);
            headers["Content-Type"] = "application/x-www-form-urlencoded";
            const res = await this.httpClient.fetch(
               self.cfg.apis.comprobantes.export,
               {
                  body: $.param(model),
                  method: "post",
                  headers,
               }
            );
            if (res.status == 200) {
               resolve(res.json());
            } else {
               reject(res);
            }
         };
      });
   }

   cancelarPago(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         self.httpClient
            .post(self.cfg.apis.comprobantes.cancelPays, json(model.request), {
               headers,
            })
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   pagar(model: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.pagar, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getPaginatedCanceled(request: PaginatedRequest): Promise<any> {
      return super.getPaginated2(
         request,
         this.cfg.apis.comprobantes.getPaginatedCanceled
      );
   }

   buscar(request: any): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.buscar, json(request))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async buscarNC(request: any): Promise<any> {
      const response = await this.httpClient.post(
         this.cfg.apis.comprobantes.buscarNC,
         json(request)
      );

      if (!response.ok) {
         return {
            status: false,
            message: response.statusText,
         };
      }

      return await response.json();
   }

   getPays(uuid: string): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.getPays.replace(":uuid", uuid))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getMonitorCancellation(): Promise<any> {
      const self = this;
      return new Promise((res, rej) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.getMonitorCancellation)
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => res(data))
            .catch((error) => rej(error));
      });
   }

   getMonitorCancellationDetail(uuid: string): Promise<any> {
      const self = this;
      return new Promise((res, rej) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.getMonitorCancellationDetail.replace(":uuid", uuid))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => res(data))
            .catch((error) => rej(error));
      });
   }

   linkTravel(model: any): Promise<any> {
      const self = this;
      return new Promise((res, rej) => {
         self.httpClient
            .post(self.cfg.apis.comprobantes.linkTravel, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => res(data))
            .catch((error) => rej(error));
      });
   }
}
