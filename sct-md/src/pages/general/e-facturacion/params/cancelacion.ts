import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject, observable, PLATFORM } from "aurelia-framework";
import { Router } from "aurelia-router";
import { PageBase } from "../../../../components/page-base";
import { ConfiguracionCancelacion } from "../../../../models/comprobantes";
import { SettingsServices } from "../../../../services/settings-services";
import { FloatControlOptions } from "../../../helpers/float-control";
import { CodigoAddService } from "./codigo-add-service";
PLATFORM.moduleName('./codigo-add-service');

@autoinject()
export class Cancelacion extends PageBase {
   ToCancel = [];
   ToPending = [];
   ToReject = [];
   ToActive = [];
   modelo: ConfiguracionCancelacion;
   @observable versionCfdi: string;
   readonly tipo: string = "cancelation";
   selectedCancel: number | null = null;
   selectedPending: number | null = null;
   selectedReject: number | null = null;
   selectedActive: number | null = null;

   constructor(
      ea: EventAggregator,
      private service: SettingsServices,
      private router: Router,
      private addCode: CodigoAddService
   ) {
      super(ea);
   }

   activate() {
      this.modelo = {
         ToCancel: [],
         ToPending: [],
         ToReject: [],
         ToActive: []
      };
   }

   attached(): void {
      const fopt = new FloatControlOptions();
      fopt.showCancel = false;
      fopt.textOk = "Guardar";
      fopt.context = this;
      fopt.canExecute = this.puedeGuardar;
      fopt.ok = this.guardar;
      this.setActions(fopt);
   }

   detached() {
      this.clearActions();
   }

   get thisType(): string {
      const tipo = `${this.tipo}_${this.versionCfdi.replace(".", "_")}`;
      return tipo;
   }

   async versionCfdiChanged() {
      if (this.versionCfdi != "") {
         this.wait(
            true,
            "Obteniendo información",
            "Espere mientras se obtiene la configuración de cancelación."
         );
         await this.actualizarOrigenDatos(this.thisType);
         this.wait(false);
      }
   }

   async actualizarOrigenDatos(tipoCuota: string) {
      try {
         const res = await this.service.get(tipoCuota);
         if (res.status) {
            setTimeout(() => {
               this.modelo = res.data.data.rootElement;
               this.ToCancel = this.modelo.ToCancel || [];
               this.ToPending = this.modelo.ToPending || [];
               this.ToReject = this.modelo.ToReject || [];
               this.ToActive = this.modelo.ToActive || [];
            }, 300);
         }
      } catch (ex) {
         this.alert(ex);
      }
   }

   onAddToCancel() {
      this.onAdd(this.ToCancel, [ ...this.ToPending, ...this.ToReject, ...this.ToActive ]).then((res) => {
         setTimeout(() => {
            this.ToCancel = res;
         }, 300);
      });
   }

   onAddToPending() {
      this.onAdd(this.ToPending, [ ...this.ToCancel, ...this.ToReject, ...this.ToActive ]).then((res) => {
         setTimeout(() => {
            this.ToPending = res;
         }, 300);
      });
   }

   onAddToReject() {
      this.onAdd(this.ToReject, [ ...this.ToPending, ...this.ToCancel, ...this.ToActive ]).then((res) => {
         setTimeout(() => {
            this.ToReject = res;
         }, 300);
      });
   }

   onAddToActive() {
      this.onAdd(this.ToActive, [ ...this.ToPending, ...this.ToCancel, ...this.ToReject ]).then((res) => {
         setTimeout(() => {
            this.ToActive = res;
         }, 300);
      });
   }

   async onAdd(data: number[], others: number[]): Promise<number[]> {
      const res = await this.addCode.execute();
      if (others.filter(e => e == res).length) {
         this.warning('No se puede agregar el código por que ya esta agregado a otra lista.');
         return data;
      }
      if (res && !data.filter((e) => e == res).length) {
         data.push(parseInt(`${res}`));
      }
      return data;
   }

   onDelCancel() {
      this.ToCancel = this.onDel(this.ToCancel, this.selectedCancel);
   }

   onDelPending() {
      this.ToPending = this.onDel(this.ToPending, this.selectedPending);
   }

   onDelReject() {
      this.ToReject = this.onDel(this.ToReject, this.selectedReject);
   }

   onDelActive() {
      this.ToActive = this.onDel(this.ToActive, this.selectedActive);
   }

   onDel(data: number[], selected: number): number[] {
      if (selected && data.filter((e) => e == selected).length) {
         const index = data.indexOf(selected);
         data.splice(index, 1);
      }
      return data;
   }

   onSelectCancel = async(item: number) => {
      this.selectedCancel= item;
   }

   onSelectPending = async(item: number) => {
      this.selectedPending = item;
   }

   onSelectReject = async(item: number) => {
      this.selectedReject = item;
   }

   onSelectActive = async(item: number) => {
      this.selectedActive = item;
   }

   puedeGuardar(): boolean {
      return this.versionCfdi != "";
   }

   async guardar(): Promise<void> {
      this.modelo.ToCancel = this.ToCancel;
      this.modelo.ToPending = this.ToPending;
      this.modelo.ToReject = this.ToReject;
      this.modelo.ToActive = this.ToActive;
      const res = await this.service.update(this.thisType, this.modelo);
      if (!res.status) {
         this.alert(res.message);
         return;
      }
      this.success(res.message);
      this.router.navigateToRoute("e-facturacion");
   }
}
