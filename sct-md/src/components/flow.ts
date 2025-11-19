/* eslint-disable @typescript-eslint/no-explicit-any */
/* eslint-disable @typescript-eslint/no-this-alias */
import { Subscription } from "aurelia-event-aggregator";
import { PageBase } from "components/page-base";

export class FlowConstants {
   static REGISTER = "flow:register";
   static STEP = "flow:step";
   static MOVE2 = "flow:move2";
   static FINISH = "flow:finish";
   static ONBACK = "flow:onback";
}

export class RegisterAction<TModel> {
   flow: IStepFlow<TModel>;
}

export class MoveAction<TModel> {
   ver = "1";
   from: string;
   to: string;
   register = true;
   model: TModel;
}

export class FinishAction<TModel> {
   model: TModel;
   action: string;
}

export interface IStepFlow<TModel> {
   name: string;
   errorMessage: string;
   validate(): boolean;
   model: TModel;
   // eslint-disable-next-line @typescript-eslint/no-explicit-any
   init(model: TModel, parameters?: { [key: string]: any });
}

export class BaseFlow<TModel> {
   history = [];
   currentStep: string;
   index = 0;
   steps = [];
   relSteps = {};
   pasos: IStepFlow<TModel>[];
   isBack: boolean;
   subReg: Subscription;
   subMov: Subscription;
   subFin: Subscription;
   changeStep: { "1": (string) => void; "2": (string) => void } = {
      "1": this.changeStepVer1,
      "2": this.changeStepVer2,
   };
   parameters: { [key: string]: any };

   constructor(private page: PageBase) {
      this.pasos = [];
      const self = this;
      this.subReg = page.ea.subscribe(
         FlowConstants.REGISTER,
         (ra: RegisterAction<TModel>) => {
            self.register(ra);
         }
      );
      this.subMov = page.ea.subscribe(
         FlowConstants.MOVE2,
         (rm: MoveAction<TModel>) => {
            self.moveTo(rm);
         }
      );
      this.subFin = page.ea.subscribe(
         FlowConstants.FINISH,
         (fa: FinishAction<TModel>) => {
            self.page[fa.action](fa.model);
         }
      );
   }

   dispose() {
      this.subFin.dispose();
      this.subMov.dispose();
      this.subReg.dispose();
   }

   addParameter(propName: string, value: any) {
      if (!this.parameters) {
         this.parameters = {};
      }
      this.parameters[propName] = value;
   }

   register(rq: RegisterAction<TModel>) {
      this.pasos.push(rq.flow);
      if (rq.flow.name == this.currentStep) {
         rq.flow.init(null, this.parameters);
      }
   }

   back(ver = "1") {
      const last = this.history.pop();
      this.isBack = true;
      const rq = new MoveAction<TModel>();
      rq.ver = ver;
      rq.from = this.currentStep;
      rq.to = last;
      rq.register = false;
      this.moveTo(rq);
      this.isBack = false;
   }

   moveTo(rq: MoveAction<TModel>) {
      const paso = this.pasos.filter((e) => e.name == this.currentStep)[0];
      if (!this.isBack && !paso.validate()) {
         this.page.notify("warning", paso.errorMessage);
         return;
      }
      this.page.ea.publish(`${FlowConstants.ONBACK}:${rq.from}`, {});
      const next = this.pasos.filter((e) => e.name == rq.to)[0];
      next.init(paso.model);
      if (rq.register) this.history.push(this.currentStep);
      const to = this.getByName(rq.to);
      this.index = to[0];
      this.changeStep[rq.ver].call(this, to[1]);
   }

   getByName(name: string): [number, string] {
      const item = this.steps.filter((e) => e == name)[0];
      const indx = this.steps.indexOf(item);
      return [indx, item];
   }

   async changeStepVer1(to: string) {
      this.currentStep = to;
      const homeEl = document.querySelector(
         ".breadcrumbs-panel.first"
      ) as HTMLDivElement;
      this.page.ea.publish("cfv-bc-update", {
         currentStep: this.relSteps[this.currentStep],
      });
      const value = `calc(-${this.index * 100}% - ${this.index * 20}px)`;
      homeEl.style.marginLeft = value;
   }

   async changeStepVer2(to: string) {
      const ndx_from = this.steps.indexOf(this.currentStep);
      const ndx_to = this.steps.indexOf(to);
      const direction = ndx_from < ndx_to ? 1 : 0;
      this.currentStep = to;
      this.page.ea.publish("cfv-bc-update", {
         currentStep: this.relSteps[this.currentStep],
      });
      const panels = document.querySelectorAll(".breadcrumbs-panel");
      const width = panels[0].getClientRects()[0].width + 5;
      const desface = direction
         ? -(width * this.index)
         : 0 - width * this.index;
      panels.forEach((panel: HTMLDivElement) => {
         panel.style.transform = `translateX(${desface}px)`;
      });
   }
}
