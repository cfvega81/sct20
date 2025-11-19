import { Config } from '../components/config';
import { inject } from 'aurelia-dependency-injection';
import { HttpClient } from 'aurelia-fetch-client';

@inject(HttpClient, Config)
export class LoggerServices {
    cfg: any;
    constructor(private httpClient: HttpClient, config: Config) {
        this.cfg = config.get();
    }
}
