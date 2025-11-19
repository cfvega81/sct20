const environment = require('../../config/environment.json');
import { HttpClient, HttpClientConfiguration, Interceptor } from "aurelia-fetch-client";
import { Aurelia } from 'aurelia-framework';
import { PLATFORM } from 'aurelia-pal';
import { Utilities } from "components/utilities";

export class AccessDeniedInterceptor implements Interceptor {
    constructor(private httpClient: HttpClient, private config: HttpClientConfiguration, private aurelia: Aurelia) {

    }

    async response(response: Response, request?: Request): Promise<Response> {
        if (response.status === 401) {
            delete this.config.defaults.headers["Authorization"];
            Utilities.delCookie("token");
            location.reload();
        }
        return response;
    }

    async responseError(error: any, request?: Request, httpClient?: HttpClient): Promise<Response> {
        let response = new Response();
        return response;
    }
}