import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import {
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import { AureliaGridInstance } from "aurelia-slickgrid/dist/commonjs/models/aureliaGridInstance.interface";
import { PageBase } from "components/page-base";
import { CuotasAlianzaGrid } from "models/cuotas";
import { ImportadorServices } from "services/importador-services";

@autoinject
export class Asociacion extends PageBase {
   title: string = "Asociacion de cuotas Alianza a socios";
   okLabel: string = "Aceptar";
   cancelLabel: string = "Cerrar";
   grid: CuotasAlianzaGrid;
   onSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;
   socio: any;
   socioAlianza: any;
   camion: any;
   cuotas: any[] = [];
   importarSocio: boolean = false;
   importarCamion: boolean = false;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private importador: ImportadorServices
   ) {
      super(ea, true);
      this.grid = new CuotasAlianzaGrid(
         "grid-cuotas-socio-asociacion-deudor-container"
      );
   }

   activate(params, routeConfig, navigationInstruction) {
      this.socioAlianza = params.socio;
      this.cuotas = params.cuotas;
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      const self = this;
      this.grid.aureliaGrid = aureliaGrid;
      this.onSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {};
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onSelectedRowsChanged
      );
   }

   async ok() {
      try {
         this.wait(
            true,
            "Importando cuotas",
            "Espere mientras se importan las cuotas seleccionadas"
         );
         this.importarCamion = false;
         this.importarSocio = false;
         if ((await this.crearSocio()) && (await this.crearCamion())) {
            var response = await this.importador.importarCuotas({
               importarCamion: this.importarCamion,
               camionId: this.camion ? this.camion.camionId : null,
               importarSocio: this.importarSocio,
               socioId: this.socio ? this.socio.id : null,
               socioAlianza: this.socioAlianza,
               cuotas: this.cuotas,
            });
            if (response.status) {
               this.notify("success", response.message);
               this.dc.ok(true);
            } else {
               this.notify("warning", response.message);
            }
         } else {
            this.notify(
               "warning",
               "No cumple con las condiciones para realizar la importación de cuotas."
            );
         }
      } catch (ex) {
         this.notify("alert", ex);
      } finally {
         this.wait(false);
      }
   }

   async crearSocio() {
      return new Promise<any>(async (resolve, reject) => {
         try {
            if (this.socio != null) {
               resolve(true);
            } else {
               var self = this;
               this.confirm({
                  confirmLabel: "Importación de socio",
                  message: "No ha seleccionado al socio, ¿ desea importarlo ?",
                  onCancel: (_) => {
                     resolve(false);
                  },
                  onOk: (_) => {
                     self.importarSocio = true;
                     self.importarCamion = true;
                     resolve(true);
                  },
               });
            }
         } catch (error) {
         } finally {
         }
      });
   }

   async crearCamion() {
      return new Promise<any>(async (resolve, reject) => {
         try {
            if (this.socio != null && this.camion != null) {
               resolve(true);
            } else {
               var self = this;
               this.confirm({
                  confirmLabel: "Importación de camión",
                  message: "No ha seleccionado el camión, ¿ desea importarlo ?",
                  onCancel: (_) => {
                     resolve(false);
                  },
                  onOk: (_) => {
                     self.importarCamion = true;
                     resolve(true);
                  },
               });
            }
         } catch (error) {
         } finally {
         }
      });
   }
}
