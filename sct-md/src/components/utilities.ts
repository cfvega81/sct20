const environment = require("../../config/environment.json");
import { HttpClient } from "aurelia-fetch-client";
import { configureHttpClient } from "main";
const AWN = new (require("awesome-notifications").default)();

export class Utilities {
   static toSeconds = 1000;
   static toMinutes = 60 * 1000;
   static toHours = 60 * 60 * 1000;
   static toDays = 24 * 60 * 60 * 1000;

   static createHttpClient(): HttpClient {
      const httpClient = new HttpClient();
      configureHttpClient(null, httpClient, false);
      return httpClient;
   }

   static deepMerge(target: any, source: any) {
      if (this.isObject(target) && this.isObject(source)) {
         for (const key in source) {
            if (this.isObject(source[key])) {
               if (!target[key]) Object.assign(target, { [key]: {} });
               this.deepMerge(target[key], source[key]);
            } else {
               Object.assign(target, { [key]: source[key] });
            }
         }
      }
      return target;
   }

   static isObject(obj: any): boolean {
      return obj !== null && typeof obj === "object";
   }

   static routeDescriptionSort(left, right) {
      const nameA = left.description.toUpperCase();
      const nameB = right.description.toUpperCase();
      if (nameA < nameB) {
         return -1;
      }
      if (nameA > nameB) {
         return 1;
      }
      return 0;
   }

   static getCookie(name: string) {
      const value = `; ${document.cookie}`;
      const parts = value.split(`; ${name}=`);
      if (parts.length === 2) {
         return parts.pop().split(";").shift();
      }
   }

   static setCookie(name: string, val: string) {
      //   const date = new Date();
      //   const value = val;
      //   const duration = 12;
      //   date.setTime(date.getTime() + (duration * Utilities.toHours));
      //   document.cookie = `${name}=${value}; expires=${date.toUTCString()}; path=/`;
   }

   static delCookie(name: string) {
      const date = new Date();
      date.setTime(date.getTime() + -1 * 24 * Utilities.toDays);
      document.cookie = `${name}=; expires=${date.toUTCString()}; path=/`;
   }

   static normalizeObject<T>(data: T, ...ignore: string[]): T {
      const result: T = { ...data };
      Object.entries(data).map((p) => {
         const [prop, value] = p;
         if (typeof(value) === "string" && !ignore.includes(prop)) {
            result[prop] = value.toUpperCase();
         } else {
            result[prop] = value;
         }
      });
      return result;
   }
}
