import { inject } from "aurelia-dependency-injection";
import { HttpClient, json } from "aurelia-fetch-client";
import { Config } from "../components/config";
import { BaseService } from "./base-service";

@inject(HttpClient, Config)
export class SettingsServices extends BaseService {
   constructor(httpClient: HttpClient, config: Config) {
      const c = config.get();
      super(httpClient, c, "");
   }

   get(name: string): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.settings.get, json(name))
            .then((response) => response.json())
            .then(this.handleError)
            .then((response) => {
               if (
                  response.data &&
                  response.data.data &&
                  typeof response.data.data == "string"
               ) {
                  response.data.data = JSON.parse(response.data.data);
               }
               return response;
            })
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   update(name, data): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.settings.update, json({ name, data }))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data2) => resolve(data2))
            .catch((error) => reject(error));
      });
   }

   updateEmail(name, data, token): Promise<any> {
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient
            .post(this.cfg.apis.settings.updateEmail, json({ name, data }))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data2) => resolve(data2))
            .catch((error) => reject(error));
      });
   }
}
