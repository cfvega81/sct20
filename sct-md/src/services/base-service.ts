import { HttpClient, json } from 'aurelia-fetch-client';
import { PaginatedRequest } from 'resources/elements/select-e';
import { Configuration } from 'components/config';
const $ = require("jquery");

function normalizeErrors(data: any): any {
   for (const propName in data.errors) {
      if (Object.prototype.hasOwnProperty.call(data.errors, propName)) {
         const property = data.errors[propName];
         let textError = '';
         for (const ndx in property) {
            if (Object.prototype.hasOwnProperty.call(property, ndx)) {
               const error = property[ndx];
               textError = `${textError}, ${error}`;
            }
         }
         const _propName = `${propName[0].toLocaleLowerCase()}${propName.substring(1)}`;
         data.errors[_propName] = textError.substr(2);
         if (propName.search(/[A-Z]/gi) > 0)
            delete data.errors[propName];
      }
   }
   return data;
}

export class BaseService {
   constructor(protected httpClient: HttpClient, protected cfg: Configuration, public paginatedUrl: string) {
   }

   handleError(data: any) {
      if (typeof (data.status) === "number" && data.status === 400) {
         let dat2 = normalizeErrors(data);
         data = {
            status: false,
            data: dat2,
            message: dat2.title
         };
      }
      return data;
   }

   getPaginated(request: PaginatedRequest): Promise<any> {
      return new Promise(async (resolve, reject) => {
         var headers = $.extend({}, this.httpClient.defaults.headers);
         headers['Content-Type'] = 'application/x-www-form-urlencoded';
         var res = await this.httpClient.fetch(this.paginatedUrl, {
            body: $.param(request),
            method: "post",
            headers
         })
         if (res.status == 200) {
            resolve(res.json());
         } else {
            reject(res);
         }
      });
   }

   getPaginated2(request: PaginatedRequest, paginatedUrl: string): Promise<any> {
      return new Promise(async (resolve, reject) => {
         var headers = $.extend({}, this.httpClient.defaults.headers);
         headers['Content-Type'] = 'application/x-www-form-urlencoded';
         var res = await this.httpClient.fetch(paginatedUrl, {
            body: $.param(request),
            method: "post",
            headers
         })
         if (res.status == 200) {
            resolve(res.json());
         } else {
            reject(res);
         }
      });
   }
}
