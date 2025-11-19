import { Config } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient, json } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class CajaServices extends BaseService {

    constructor(httpClient: HttpClient, config: Config) {
        let c = config.get();
        super(httpClient, c, c.apis.caja.getPaginated);
    }

    register(model): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.caja.registrar, json(model))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    obtenerSaldo(): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.caja.getSaldo)
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }
}
