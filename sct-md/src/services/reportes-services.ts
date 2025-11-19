import { HttpClient, json } from "aurelia-fetch-client";
import { inject } from "aurelia-framework";
import { Config } from "../components/config";
import { BaseService } from "./base-service";

@inject(HttpClient, Config)
export class ReporteServices extends BaseService {
   constructor(httpClient: HttpClient, config: Config) {
      const c = config.get();
      super(httpClient, c, "");
   }

   relacionCuotasPendientesPorPagar(
      model: IRelacionCuotasPendientesPorPagarRequest
   ): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.reportes.relacionCuotasPendientesPorPagar,
               json(model)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }
}

export interface IRelacionCuotasPendientesPorPagarRequest {
   socio_id?: number;
   desde?: Date;
   hasta?: Date;
}

export interface IIngresosPorManejoDeCuentaRequest {
   fecha_inicial?: Date;
   fecha_final?: Date;
}