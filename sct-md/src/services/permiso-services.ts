import { Config, Configuration } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient, json } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class PermisoServices extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, c.apis.permiso.getPaginated);
   }

   get(id): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.get.replace(":id", id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   register(model, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.permiso.register, json(model), { headers })
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   update(model, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.permiso.update, json(model), { headers })
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   suspend(id, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.permiso.suspend, json(id), { headers })
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   activate(id, token): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient.post(this.cfg.apis.permiso.activate, json(id), { headers })
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getAll(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.getAll)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getSelection(ids): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.getSelection, json(ids))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getAssigned(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.getAssigned.replace(":id", id))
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

   getUntrucked(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.permiso.getUntrucked.replace(":id", id))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   find(request: any): Promise<any> {
      return new Promise((res, rej) => {
         this.httpClient.post(this.cfg.apis.permiso.find, json(request))
            .then(response => response.json())
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }
}
