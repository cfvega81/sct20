import { HttpClient, json } from "aurelia-fetch-client";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { GenericResponse } from "models/generic";
import {
   BuscarContrareciboRequest,
   BuscarContrareciboV2Request,
   CancelarContrareciboViaje,
   ConsultarViajesRequest,
   EditarContrareciboViaje,
   OperacionEnum,
   RegistrarContrareciboViaje,
   RegistrarOrdenTrabajoRequest,
} from "models/viajes";
import { PaginatedRequest } from "resources/elements/select-e";
import { ConciliacionViajeRequest, ObtenerContrareciboOptions } from "types";
import { BaseService } from "./base-service";

@inject(HttpClient, Config)
export class ViajeServices extends BaseService {
   c: Configuration;

   constructor(httpClient: HttpClient, config: Config) {
      const c = config.get();
      super(httpClient, c, c.apis.viajes.getPaginated);
      this.c = c;
   }

   getPaginatedODT(request: PaginatedRequest): Promise<any> {
      return super.getPaginated2(request, this.c.apis.viajes.getPaginatedODT);
   }

   registrarContrarecibo(request: RegistrarContrareciboViaje): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.registrarContrarecibo, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   editarContrarecibo(request: EditarContrareciboViaje): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.viajes.editarContrarecibo.replace(
                  ":id",
                  `${request.contrareciboId}`
               ),
               json(request)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   cancelarContrarecibo(request: CancelarContrareciboViaje): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.viajes.cancelarContrarecibo.replace(
                  ":id",
                  `${request.contrareciboId}`
               ),
               json(request)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   registrarOdt(
      request: RegistrarOrdenTrabajoRequest
   ): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.registrarOdt, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   hacerOperacion(id: OperacionEnum, request: any): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.viajes.doOperation.replace(":id", `${id}`),
               json(request)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   buscar(request: BuscarContrareciboRequest): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.find, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   buscar2(request: BuscarContrareciboV2Request): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.find2, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async obtenerPorNC(id: number): Promise<GenericResponse> {
      const response = await this.httpClient.post(
         this.cfg.apis.viajes.obtenerPorNC.replace(":id", `${id}`)
      );
      if (!response.ok) {
         return {
            message: response.statusText,
            status: false,
         };
      }
      return await response.json();
   }

   async limpiarPorNC(id: number): Promise<GenericResponse> {
      const response = await this.httpClient.post(
         this.cfg.apis.viajes.limpiarPorNC.replace(":id", `${id}`)
      );
      if (!response.ok) {
         return {
            message: response.statusText,
            status: false,
         };
      }
      return await response.json();
   }

   obtenerOdts(id: number): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.obtenerOdts.replace(":id", `${id}`))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   obtenerOdt(id: number): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.obtenerOdt.replace(":id", `${id}`))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   consultar(request: ConsultarViajesRequest): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.consultar, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   conciliacion(request: ConciliacionViajeRequest): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.viajes.conciliacion, json(request))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   obtenerContrarecibo(
      id: number,
      options: ObtenerContrareciboOptions = { traerHijosInactivos: true }
   ): Promise<GenericResponse> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.viajes.obtenerContrarecibo.replace(":id", `${id}`),
               json(options)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }
}
