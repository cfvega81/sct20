import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PLATFORM } from "aurelia-pal";
import { Router, RouterConfiguration } from "aurelia-router";
import environment from "config/environment.json";
import { AuthorizeStep } from "pipeline-steps/authorize-step";
import { Subscription } from "rxjs";
import { EmployeeServices } from "services/employee-services";
import { routes } from "./routes";

@autoinject()
export class App {
   public router: Router;
   public appTitle: string;
   public shortName: string;
   version: string;
   isWaiting: boolean;
   steps: Array<any>;
   currentStep: string;
   subscription: Subscription;

   constructor(
      private employeeSvc: EmployeeServices,
      private ea: EventAggregator
   ) {
      this.version = environment.version;
      this.appTitle = environment.appTitle;
      window["_self"] = this;
      this.isWaiting = false;
      this.ea.subscribe("cfv-bc", (options) => {
         this.steps = options.steps;
         this.currentStep = options.currentStep;
      });
      this.ea.subscribe("cfv-bc-update", (options) => {
         this.currentStep = options.currentStep;
      });
      this.ea.subscribe("cfv-bc-destroy", () => {
         this.steps = null;
         this.currentStep = null;
      });
   }

   activate() {
      this.employeeSvc.current().then((response) => {
         const employee = response.data;
         window["_self"]["_emp"] = employee;
         this.shortName = `${employee.firstname.split(" ")[0]} ${
            employee.lastnameF
         }`;
      });
   }

   public configureRouter(
      config: RouterConfiguration,
      router: Router
   ): Promise<void> | PromiseLike<void> | void {
      this.router = router;
      config.title = environment.appTitle;
      config.addAuthorizeStep(AuthorizeStep);
      config.map(routes());
      config.mapUnknownRoutes(PLATFORM.moduleName("pages/helpers/not-found"));
   }

   logout() {
      const self = window["_self"];
      self.router.navigateToRoute("logout");
   }
}
