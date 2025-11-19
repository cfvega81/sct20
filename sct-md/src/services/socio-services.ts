import { inject } from "aurelia-dependency-injection";
import { HttpClient, json } from "aurelia-fetch-client";
import { NotifyComponent } from "components/notify-component";
import { Config } from "../components/config";
import { BaseService } from "./base-service";

@inject(HttpClient, Config, NotifyComponent)
export class SocioServices extends BaseService {
   constructor(
      httpClient: HttpClient,
      config: Config,
      private notify: NotifyComponent
   ) {
      const c = config.get();
      super(httpClient, c, c.apis.socio.getPaginated);
   }

   get(id): Promise<any> {
      return new Promise<any>((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.get.replace(":id", id))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   register(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.register, json(model))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   update(model): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.update, json(model))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   changeRfc(id, token, model): Promise<any> {
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient
            .post(
               this.cfg.apis.socio.changeRfc.replace(":id", id),
               json(model),
               { headers }
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   changeCurp(id, token, model): Promise<any> {
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient
            .post(
               this.cfg.apis.socio.changeCurp.replace(":id", id),
               json(model),
               { headers }
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   suspend(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.suspend, json(id))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   activate(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.activate, json(id))
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getAll(): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.getAll)
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getConcessions(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.getConcessions.replace(":id", id))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getTrucks(id): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.getTrucks.replace(":id", id))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   saveConcessions(socioId, token, request): Promise<any> {
      return new Promise((resolve, reject) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         this.httpClient
            .post(
               this.cfg.apis.socio.saveConcessions.replace(":id", socioId),
               json(request),
               { headers }
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   saveTrucks(socioId, request): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(
               this.cfg.apis.socio.saveTrucks.replace(":id", socioId),
               json(request)
            )
            .then((response) => response.json())
            .then(this.handleError)
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   getSelection(ids): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.getSelection, json(ids))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   cargarSocios(files: FileList, token: string): Promise<any> {
      return new Promise((res, rej) => {
         const headers = this.httpClient.defaults.headers as Headers;
         headers["Authorization-Operation"] = token;
         const file = files[0];
         const fd = new FormData();
         fd.append("file", file);
         this.httpClient
            .post(this.cfg.apis.socio.load, fd)
            .then((response) => response.json())
            .then((response) => res(response))
            .catch((err) => rej(err));
      });
   }

   find(request: any): Promise<any> {
      return new Promise((res, rej) => {
         this.httpClient
            .post(this.cfg.apis.socio.find, json(request))
            .then((response) => response.json())
            .then((response) => res(response))
            .catch((err) => rej(err));
      });
   }

   tasks(id: any): Promise<any> {
      return new Promise((resolve, reject) => {
         this.httpClient
            .post(this.cfg.apis.socio.tasks.replace(":id", id))
            .then((response) => response.json())
            .then((data) => resolve(data))
            .catch((error) => reject(error));
      });
   }

   cargarCarta(id: any, files: FileList): Promise<any> {
      return new Promise((res, rej) => {
         const file = files[0];
         const fd = new FormData();
         fd.append("file", file);
         this.httpClient
            .post(this.cfg.apis.socio.loadLetter.replace(":id", id), fd)
            .then((response) => res(response))
            .catch((err) => rej(err));
      });
   }

   descargarRFCs(): Promise<any> {
      return new Promise((resolve, reject) => {
         (async function() {
            try {
               const response = await this.httpClient.post(
                  this.cfg.apis.socio.getRFCs,
                  null,
                  { cache: "no-cache" }
               );
               if (response.headers.has("Content-Disposition")) {
                  const blob = await response.blob();
                  const url = window.URL.createObjectURL(blob);
                  const link = document.createElement("a");
                  link.href = url;
                  link.download = response.headers
                     .get("Content-Disposition")
                     .split("=")[1]
                     .split(";")[0];
                  link.click();
                  await this.notify.confirm(
                     "¿Deseas abrir la pagina del SAT para la validación de RFCs?",
                     "",
                     () => {
                        window.open(
                           "https://portalsat.plataforma.sat.gob.mx/ConsultaRFC/"
                        );
                     }
                  );
               } else {
                  const json = await response.json();
                  if (!json.status) {
                     throw json.message;
                  }
                  this.notify.success(json.message);
               }
            } catch (ex) {
               this.notify.error(ex);
            }
         })();
      });
   }
}
