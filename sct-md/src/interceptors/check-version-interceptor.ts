import {
   HttpClient,
   HttpClientConfiguration,
   Interceptor,
} from "aurelia-fetch-client";
import { Aurelia } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import { Utilities } from "components/utilities";
import environment from "config/environment.json";

export class CheckVersionInterceptor implements Interceptor {
   notify = new NotifyComponent();

   constructor(
      private httpClient: HttpClient,
      private config: HttpClientConfiguration,
      private aurelia: Aurelia
   ) {}

   async response(response: Response, request?: Request): Promise<Response> {
      let b = !response.headers.has("SCT-Version");

      b =
         b ||
         (response.headers.has("SCT-Version") &&
            response.status !== 401 &&
            response.headers.get("SCT-Version") !== environment.version);

      if (
         !response.url.includes("/api/v1/auth/login") &&
         !response.url.includes("/api/v1/printer") &&
         response.url !== "" &&
         b
      ) {
         await this.reload();
      }

      return response;
   }

   async reload() {
      this.notify.warning(
         "Debe actualizar el navegador para continuar con sus actividades, el sistema se reiniciara en 5 segundos."
      );
      Utilities.delCookie("version");
      Utilities.delCookie("token");
      setTimeout(() => {
         location.reload();
      }, 5000);
   }

   async responseError(
      error: any,
      request?: Request,
      httpClient?: HttpClient
   ): Promise<Response> {
      const response = new Response();
      return response;
   }
}
