import { Config, Configuration } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient, json } from 'aurelia-fetch-client';
import { BaseService } from './base-service';

@inject(HttpClient, Config)
export class BancoServices extends BaseService {

    constructor(httpClient: HttpClient, config: Config) {
        let c = config.get();
        super(httpClient, c, c.apis.banco.getPaginated);
    }

    get(id): Promise<any> {
        return new Promise<any>((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.get.replace(':id', id))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    register(model): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.register, json(model))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    update(model): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.update, json(model))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    suspend(id): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.suspend, json(id))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    activate(id): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.activate, json(id))
                .then(response => response.json())
                .then(this.handleError)
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    getAll(): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.getAll)
                .then(response => response.json())
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

    getByStatus(estatus: number): Promise<any> {
        return new Promise((resolve, reject) => {
            this.httpClient.post(this.cfg.apis.banco.getByStatus.replace(":status", `${estatus}`))
                .then(response => response.json())
                .then(data => resolve(data))
                .catch(error => reject(error));
        });
    }

}
