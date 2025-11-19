import { inject } from "aurelia-dependency-injection";
import { HttpClient, json } from "aurelia-fetch-client";
import { Aurelia } from "aurelia-framework";
import { Utilities } from "components/utilities";
import { Config } from "../components/config";
import { BaseService } from "./base-service";

@inject(Aurelia, HttpClient, Config)
export class AuthServices extends BaseService {
   isAuthenticated = false;

   constructor(
      private aurelia: Aurelia,
      httpClient: HttpClient,
      config: Config
   ) {
      super(httpClient, config.get(), "");
   }

   activate() {
      this.isAuthenticated = false;
   }

   clear() {
      this.isAuthenticated = false;
      Utilities.delCookie("token");
   }

   login(loginInfo): Promise<any> {
      this.clear();
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.login, json(loginInfo))
            .then((response) => {
               return response.json();
            })
            .then((data) => {
               if (data.status) {
                  this.isAuthenticated = true;
               }
               resolve(data);
            })
            .catch((error) => reject(error));
      });
   }

   logout(): Promise<any> {
      this.clear();
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.logout, null)
            .then((response) => {
               return response.json();
            })
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   validate(route: string): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.validate, json(route))
            .then((response) => {
               return response.json();
            })
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   changePassword(passwordInfo): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.changePassword, json(passwordInfo))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   restorePassword(token, passwordInfo): Promise<any> {
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient
            .post(this.cfg.apis.auth.restorePassword, json(passwordInfo))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async getPermissions(user_id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.getPermissions, user_id)
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async authorize(model): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.authorize, json(model))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   async requestAuthorize(model): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.auth.requestAuthorize, json(model))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }
}
