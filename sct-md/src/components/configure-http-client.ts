import { HttpClient } from "aurelia-fetch-client";
import { Aurelia, autoinject } from "aurelia-framework";
import { configureHttpClient } from "main";

@autoinject
export class ConfigureHttpClient {
    constructor(private httpClient: HttpClient, private aurelia: Aurelia) {
        configureHttpClient(aurelia, httpClient);
    }
}