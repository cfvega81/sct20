import { Config } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class DashServices extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, "");
   }

   facturacion(): Promise<any> {
      return new Promise((res, rej) => {
         this.httpClient.post(this.cfg.apis.dash.facturacion, null)
            .then(response => response.json())
            .then(this.handleError)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   facturacionCuotas(mes: number, anio: number): Promise<any> {
      return new Promise((res, rej) => {
         this.httpClient.post(this.cfg.apis.dash.cuotas + `/${anio}/${mes}`, null)
            .then(response => response.json())
            .then(this.handleError)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   facturacionViajes(mes: number, anio: number): Promise<any> {
      return new Promise((res, rej) => {
         this.httpClient.post(this.cfg.apis.dash.viajes + `/${anio}/${mes}`, null)
            .then(response => response.json())
            .then(this.handleError)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }
}
