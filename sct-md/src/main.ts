declare global {
   interface Window {
      prototype: Window;
      Popper: any;
      moment: any;
      jQuery: any;
      $: any;
      bootstrap: any;
      AWN: any;
      select2: any;
      _self: any;
   }
}

import {
   HttpClient,
   RetryInterceptor,
   retryStrategy,
} from "aurelia-fetch-client";
import { Aurelia } from "aurelia-framework";
import { PLATFORM } from "aurelia-pal";
import { Notifier } from "components/notifier";
import { TheSidebar } from "components/the-sidebar";
import { Utilities } from "components/utilities";
import environment from "config/environment.json";
import { AccessDeniedInterceptor } from "interceptors/access-denied-interceptor";
import { CheckVersionInterceptor } from "interceptors/check-version-interceptor";
import { ForbiddenInterceptor } from "interceptors/forbidden-interceptor";
import { RefreshTokenInterceptor } from "interceptors/refresh-token-interceptor";
import * as momentLoad from "moment";
import { DataTables } from "./components/data-tables";
const AWN = new (require("awesome-notifications").default)();

window.Popper = require("popper.js").default;
window.bootstrap = require("bootstrap");
window.jQuery = window.$ = require("jquery");
window.AWN = AWN;
window.moment = momentLoad.default;
window.select2 = require("select2");

export function configureHttpClient(
   aurelia: Aurelia,
   _httpClient: HttpClient = undefined,
   registerAurelia = true
) {
   let httpClient = _httpClient ?? new HttpClient();

   httpClient = httpClient.configure((config) => {
      config.defaults.headers = config.defaults.headers || {};
      config.defaults.credentials = "include";
      config.defaults.mode = "cors";
      if (Utilities.getCookie("token")) {
         config.defaults.headers["Authorization"] =
            Utilities.getCookie("token");
      }
      if (environment.version) {
         config.defaults.headers["SCT-Version"] = environment.version;
      }

      config.interceptors.length = 0;

      config
         .withBaseUrl("api/")
         .withInterceptor(new RefreshTokenInterceptor(config))
         .withInterceptor(
            new AccessDeniedInterceptor(httpClient, config, aurelia)
         )
         .withInterceptor(new ForbiddenInterceptor(AWN))
         .withInterceptor(
            new CheckVersionInterceptor(httpClient, config, aurelia)
         )
         .withInterceptor(
            new RetryInterceptor({
               maxRetries: 3,
               interval: 500,
               strategy: retryStrategy.incremental,
               beforeRetry: (request: Request, client: HttpClient) => {
                  console.log("attemp");
                  return request;
               },
            })
         );
   });

   if (registerAurelia && aurelia)
      aurelia.container.registerInstance(HttpClient, httpClient);
}

export function configure(aurelia: Aurelia): void {
   aurelia.use
      .standardConfiguration()
      .eventAggregator()
      .plugin(PLATFORM.moduleName("aurelia-dialog"), (config) => {
         config.useDefaults();
         config.useResource("attach-focus");
         config.settings.lock = true;
         config.settings.centerHorizontalOnly = false;
         config.settings.keyboard = false;
      })
      .plugin(PLATFORM.moduleName("aurelia-slickgrid"))
      .plugin(PLATFORM.moduleName("aurelia-validation"))
      .feature(PLATFORM.moduleName("resources/index"));

   aurelia.use.developmentLogging(environment.debug ? "debug" : "warn");

   aurelia.container.registerInstance(
      Notifier,
      aurelia.container.get(Notifier)
   );
   aurelia.container.registerInstance(
      TheSidebar,
      aurelia.container.get(TheSidebar)
   );
   aurelia.container.registerTransient(DataTables);

   if (Utilities.getCookie("version") !== environment.version) {
      Utilities.setCookie("version", environment.version);
   }

   configureHttpClient(aurelia);

   //Uncomment the line below to enable animation.
   aurelia.use.plugin(PLATFORM.moduleName("aurelia-animator-css"));
   Utilities.getCookie("token")
      ? aurelia.start().then(() => aurelia.setRoot(PLATFORM.moduleName("app")))
      : aurelia
           .start()
           .then(() =>
              aurelia.setRoot(PLATFORM.moduleName("pages/auth/login"))
           );
}
