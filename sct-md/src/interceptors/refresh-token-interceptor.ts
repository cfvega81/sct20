const environment = require('../../config/environment.json');
import { HttpClient, HttpClientConfiguration, Interceptor } from "aurelia-fetch-client";
import { Utilities } from "components/utilities";

export class RefreshTokenInterceptor implements Interceptor {
    constructor(private config: HttpClientConfiguration) {

    }

    async response(response: Response, request?: Request): Promise<Response> {
        if (response.headers.has("Refresh-Token") && response.status !== 401) {
            const token = response.headers.get("Refresh-Token");
            if (token !== Utilities.getCookie("token")) {
                this.config.defaults.headers = { "Authorization": token };
                Utilities.setCookie("token", token);
            }
        }
        return response;
    }

    async responseError(error: any, request?: Request, httpClient?: HttpClient): Promise<Response> {
        let response = new Response();
        return response;
    }
}
