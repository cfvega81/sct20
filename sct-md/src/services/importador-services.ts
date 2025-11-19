import { HttpClient, json } from "aurelia-fetch-client";
import { autoinject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { BaseService } from "./base-service";

@autoinject
export class ImportadorServices extends BaseService {
    c: Configuration;

    constructor(httpClient: HttpClient, config: Config) {
        let c = config.get();
        super(httpClient, c, c.apis.liquidaciones.getPaginated);
    }

    async obtenerCuotasPendientes(): Promise<any> {
        var self = this;
        return new Promise((resolve, reject) => {
            self.httpClient.post(self.cfg.apis.importador.obtenerSociosDeudores)
                .then(response => response.json())
                .then(self.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    async obtenerSocios(ids: number[]): Promise<any> {
        var self = this;
        return new Promise((resolve, reject) => {
            self.httpClient.post(self.cfg.apis.importador.obtenerSocios, json(ids))
                .then(response => response.json())
                .then(self.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    async obtenerCuotasImportadas(socioId: number): Promise<any> {
        var self = this;
        return new Promise((resolve, reject) => {
            self.httpClient.post(self.cfg.apis.importador.obtenerCuotasImportadas.replace(":socioId", `${socioId}`))
                .then(response => response.json())
                .then(self.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error))
                ;
        });
    }

    async importarCuotas(model: any): Promise<any> {
        var self = this;
        return new Promise((resolve, reject) => {
            self.httpClient.post(self.cfg.apis.importador.importarCuotas, json(model))
                .then(response => response.json())
                .then(self.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error))
                ;
        });
    }

}