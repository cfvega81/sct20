import { HttpClient, json } from "aurelia-fetch-client";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import {
   BusquedaLiquidacionesModel,
   CancelarLiquidacionModel,
   GenerarLiquidacionesModel,
} from "models/liquidaciones";
import {
   EntregarPolizaModel,
   GenerarChequeModel,
   GenerarTransferModel,
} from "types";
import { GenericResponse } from "../models/generic";
import { BaseService } from "./base-service";

@inject(HttpClient, Config)
export class LiquidacionesServices extends BaseService {
   c: Configuration;

   constructor(httpClient: HttpClient, config: Config) {
      const c = config.get();
      super(httpClient, c, c.apis.liquidaciones.getPaginated);
   }

   generate(model: GenerarLiquidacionesModel): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.generate, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   cancel(model: CancelarLiquidacionModel, tokenAuth: string): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = tokenAuth;
         self.httpClient
            .post(self.cfg.apis.liquidaciones.cancel, json(model), { headers })
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   get(id: number): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.get.replace(":id", `${id}`))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   search(model: BusquedaLiquidacionesModel): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.search, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   generateTransfer(model: GenerarTransferModel): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.generateTransfer, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   generateCheck(model: GenerarChequeModel): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.generateCheck, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   deliver(model: EntregarPolizaModel): Promise<any> {
      const self = this;
      return new Promise((resolve, reject) => {
         self.httpClient
            .post(self.cfg.apis.liquidaciones.deliver, json(model))
            .then((response) => response.json())
            .then(self.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async registrarRelacionNC(notaCreditoId, detalle): Promise<GenericResponse> {
      const response = await this.httpClient.post(
         this.cfg.apis.liquidaciones.registrarRelacionNC,
         json({ notaCreditoId, detalle })
      );

      if (!response.ok) {
         return {
            message: response.statusText,
            status: false,
         };
      }

      return await response.json();
   }
}
