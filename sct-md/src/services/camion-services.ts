import { Config, Configuration } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient, json } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class CamionServices extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, c.apis.camion.getPaginated);
   }

   get(id): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.get.replace(':id', id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   register(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.register, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   update(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.update, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   suspend(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.suspend, json(id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   activate(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.activate, json(id))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getAll(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.getAll)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }
   getAssigned(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.getAssigned.replace(":id", id))
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   getUnassigned(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.camion.getUnassigned)
            .then(response => response.json())
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }
}
