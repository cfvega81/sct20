import { Config, Configuration } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient, json } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class ClienteServices extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, c.apis.cliente.getPaginated);
   }

   get(id): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient.post(`${this.cfg.apis.cliente.get}/${id}`)
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   register(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cliente.register, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   update(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cliente.update, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   changeRfc(id, token, model): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.cliente.changeRfc.replace(":id", id), json(model), { headers })
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   suspend(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cliente.suspend, json(id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   activate(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cliente.activate, json(id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getAll(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.cliente.getAll)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }
   getAssigned(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(`${this.cfg.apis.permiso.getAssigned}/${id}`)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getUnassigned(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.getUnassigned)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }
}
