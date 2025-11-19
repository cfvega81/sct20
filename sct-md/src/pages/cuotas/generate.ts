import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PageBase } from "components/page-base";
import { CuotaService } from 'services/cuota-service';
import { GenerarCuotaModel } from 'models/cuotas';
import { BaseFlow } from 'components/flow';

@inject(CuotaService, Router, EventAggregator)
export class Generate extends PageBase {
   title = "Cuotas";
   flow: BaseFlow<GenerarCuotaModel>;
   model: GenerarCuotaModel;
   bcSteps = [
      { name: "type", title: "Audiencia", icon: "map-signs" },
      { name: "card", title: "Cardinalidad", icon: "slack-hash", isBrand: true },
      { name: "sele", title: "Seleción", icon: "question-circle" },
      { name: "dimm", title: "Dimensión", icon: "cloudsmith", isBrand: true },
      { name: "edit", title: "Datos", icon: "edit" },
      { name: "very", title: "Verificación", icon: "tasks" },
      { name: "ennd", title: "Terminar", icon: "flag-checkered" },
   ];

   constructor(private svc: CuotaService, private router: Router, ea: EventAggregator) {
      super(ea);
      this.model = new GenerarCuotaModel();
      this.initFlow();
   }

   initFlow() {
      this.flow = new BaseFlow<GenerarCuotaModel>(this);
      this.flow.currentStep = "audiencia";
      this.flow.steps = [
         "audiencia", "cardinal", "seleccionarSocio", "seleccionarSocios", "seleccionarPermiso", "dimensionSocios", "datos",
         "verificar", "finalizar"];
      this.flow.relSteps = {
         "audiencia": "type",
         "cardinal": "card",
         "seleccionarSocio": "sele",
         "seleccionarSocios": "sele",
         "seleccionarPermiso": "sele",
         "dimensionSocios": "dimm",
         "datos": "edit",
         "verificar": "very",
         "finalizar": "ennd"
      };

   }

   async generar(model: GenerarCuotaModel) {
      this.model = model;
      this.wait(true, "Generando Cuota", "Espere mientras se genera la cuota");
      let res = await this.svc.generate(this.model);
      if (res.status) {
         this.notify("success", res.message);
         this.router.navigateToRoute("cuotas");
      } else {
         this.notify("alert", res.message);
      }
      this.wait(false);
   }

   attached() {
      super.attached();
      this.setBreadcrumbs({ steps: this.bcSteps, currentStep: "type" });
   }

   detached() {
      this.flow.dispose();
      this.clearBreadcrumbs();
   }
}
