import { Config } from '../components/config';
import { HttpClient, json } from 'aurelia-fetch-client';
import { autoinject } from "aurelia-framework";
import { BaseService } from './base-service';

@autoinject
export class CuotaService extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, c.apis.cuota.getPaginated);
   }

   async generate(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cuota.generate, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async porPagarSocio(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cuota.porPagarSocio.replace(":id", id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async pagadasSocio(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cuota.pagadasSocio.replace(":id", id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async pagadasSocioSinComprobante(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cuota.pagadasSocioSinComprobante.replace(":id", id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async canceladasSocio(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cuota.canceladasSocio.replace(":id", id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async pagar(model, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         if (token) {
            headers["Authorization-Operation"] = token;
         }
         this.httpClient.post(this.cfg.apis.cuota.pagar, json(model), { headers })
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async cancelar(model): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         this.httpClient.post(this.cfg.apis.cuota.cancelar, json(model.items))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async cancelarPago(model, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.cuota.cancelarPago, json(model))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   async cancelarCuotasPagadas(model, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.cuota.cancelarCuotasPagadas, json(model))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }
}
