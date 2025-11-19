const environment = require("../../config/environment.json");
import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { NavigationInstruction, Next, Redirect } from "aurelia-router";
import { Utilities } from "components/utilities";
import { AuthServices } from "services/auth-services";

@inject(AuthServices, EventAggregator)
export class AuthorizeStep {
   constructor(
      private authServices: AuthServices,
      private ea: EventAggregator
   ) {}

   async run(
      navigationInstruction: NavigationInstruction,
      next: Next
   ): Promise<any> {
      const response = await this.authServices.validate(
         navigationInstruction.fragment
      );

      if (!response.status) {
         this.ea.publish("notify", {
            type: "warning",
            message: "No tiene permitido el acceso a esta opción.",
         });
         return next.cancel();
      }

      if (
         navigationInstruction
            .getAllInstructions()
            .some((i) => i.config.settings.auth)
      ) {
         if (!this.isAuthenticated()) {
            return next.cancel(new Redirect("logout"));
         }
      }
      return next();
   }

   isAuthenticated(): boolean {
      const token = Utilities.getCookie("token");
      return typeof token === "string" && token.length > 10;
   }
}
