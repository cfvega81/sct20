import { Interceptor, HttpClient } from "aurelia-fetch-client";

export class ForbiddenInterceptor implements Interceptor {
    constructor(private notifier: any) {

    }

    async response(response: Response, request?: Request): Promise<Response> {
        if (response.status === 403) {
            this.notifier['warning']('No tiene permitido usar esta función.');
            return;
        }
        return response;
    }

    async responseError(error: any, request?: Request, httpClient?: HttpClient): Promise<Response> {
        let response = new Response();
        return response;
    }
}
