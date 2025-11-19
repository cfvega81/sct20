import { HttpClient, json } from 'aurelia-fetch-client';
import { inject } from 'aurelia-dependency-injection';
import { BaseService } from './base-service';
import { Config, Configuration } from 'components/config';

@inject(HttpClient, Config)
export class FeServices extends BaseService {

   constructor(httpClient: HttpClient, config: Config) {
      let c = config.get();
      super(httpClient, c, c.apis.fe.getPaginated);
   }

   obtener(type: string, ver: string, stype: string, code: string): Promise<any> {
      return new Promise((resolve, reject) => {
         let url = this.cfg.apis.fe.get
            .replace(":type", type)
            .replace(":ver", ver)
            .replace(":stype", stype)
            .replace(":code", code);

         this.httpClient.post(url)
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   obtenerTodos(type: string, ver: string, stype: string, prop: string = null, code: string = null): Promise<any> {
      return new Promise((resolve, reject) => {
         let url = '';
         if (prop != null) {
            url = this.cfg.apis.fe.getAllFiltered
               .replace(":type", type)
               .replace(":ver", ver)
               .replace(":stype", stype)
               .replace(":prop", prop)
               .replace(":code", code);
         }
         else {
            url = this.cfg.apis.fe.getAll
               .replace(":type", type)
               .replace(":ver", ver)
               .replace(":stype", stype);
         }

         this.httpClient.post(url)
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   guardarConfigComprobante(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.fe.guardarConfigComprobante, json(model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   obtenerConfigComprobante(name): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.fe.obtenerConfigComprobante.replace(':name', name))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   guardarConfigFE(request): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = request.token;
         this.httpClient.post(this.cfg.apis.fe.guardarConfigFE, json(request.model))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   obtenerConfigFe(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient.post(this.cfg.apis.fe.obtenerConfigFE)
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   cargarCatalogosCer(model: any): Promise<any> {
      return new Promise((res, rej) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         let files: FileList = model.files;
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadGeneralCer, fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   cargarCatalogosKey(model: any): Promise<any> {
      return new Promise((res, rej) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         let files: FileList = model.files;
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadGeneralKey, fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   cargarCatalogosPfx(model: any): Promise<any> {
      return new Promise((res, rej) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         let files: FileList = model.files;
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadGeneralPfx, fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   changeKeyPassword(model: any): Promise<any> {
      return new Promise((resolve, reject) => {
         let headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = model.token;
         this.httpClient.post(this.cfg.apis.fe.changeKeyPassword, json(model.password))
            .then(response => response.json())
            .then(this.handleError)
            .then(data => resolve(data))
            .catch(error => reject(error));
      });
   }

   cargarCatalogosGenerales(ver: string, files: FileList): Promise<any> {
      return new Promise((res, rej) => {
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadGeneralCatalogs.replace(":ver", ver), fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   cargarCatalogosPorteGenerales(ver: string, files: FileList): Promise<any> {
      return new Promise((res, rej) => {
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadPorteCatalogs.replace(":ver", ver), fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   cargarCatalogosProductos(ver: string, files: FileList): Promise<any> {
      return new Promise((res, rej) => {
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadProductCatalogs.replace(":ver", ver), fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }

   cargarCatalogosProductosPorte(ver: string, files: FileList): Promise<any> {
      return new Promise((res, rej) => {
         var file = files[0];
         var fd = new FormData();
         fd.append("file", file);
         this.httpClient.post(this.cfg.apis.fe.loadPorteProductCatalogs.replace(":ver", ver), fd)
            .then(response => res(response))
            .catch(err => rej(err));
      });
   }
}
