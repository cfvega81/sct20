import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { EventAggregator } from 'aurelia-event-aggregator';
import { DataTables } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { DialogService } from 'aurelia-dialog';
import { Edit } from './edit';
import { Suspend } from './suspend';
import { Activate } from './activate';
import { CamionServices } from 'services/camion-services';
import { PLATFORM } from 'aurelia-framework';
const textHelp = require("helps/camiones.md").default;
PLATFORM.moduleName("./edit");
PLATFORM.moduleName("./suspend");
PLATFORM.moduleName("./activate");

@inject(CamionServices, DataTables, Router, DialogService, Config, EventAggregator)
export class Index extends PageBase {
   tableId = 'camiones-table';
   cfg: Configuration;
   selected: any;

   constructor(private svc: CamionServices, private dt: DataTables, private router: Router, private ds: DialogService, config: Config, ea: EventAggregator) {
      super(ea);
      this.cfg = config.get();
   }

   activate() {
      this.setHelp(textHelp);
   }

   deactivate() {
      this.clearHelp();
      super.deactivate();
   }

   attached() {
      var self = this;
      this.dt.init({
         tableId: this.tableId,
         onSelected: function (e, dt, type, indexes) {
            self.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: function (e, dt, type, indexes) {
            self.selected = null;
         },
         context: this,
         options: {
            columnDefs: [
               { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
               url: this.cfg.apis.camion.getPaginated
            },
            columns: [
               { data: 'numero' },
               { data: 'placas' },
               { data: 'claveVehicular' },
               { data: 'modelo' },
               {
                  data: 'estatus', name: 'email', render: function (data, type) {
                     if (type === "display") {
                        let title = data ? 'Activo' : 'Suspendido';
                        let className = data ? 'check-circle text-success' : 'ban text-danger';
                        return `<em class='fas fa-fw fa-${className}' title="${title}"></em>`;
                     }
                     return data;
                  }
               }
            ]
         }
      });
      super.attached();
   }

   add() {
      this.router.navigateToRoute('camiones-add');
   }

   async edit() {
      this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
      var response = await this.svc.get(this.selected.camionId);
      this.wait(false);

      if (response.status) {
         let model = {
            info: response.data,
            errors: null
         };

         while (true) {
            let onClose = await this.ds.open({ viewModel: Edit, model: model, lock: true }).whenClosed();
            if (onClose.wasCancelled) {
               break;
            }

            this.wait(true, "Actualizando...", "Espere mientras se actualiza los datos del registro.");
            var data = await this.svc.update(model.info);
            this.wait(false);
            if (data.status) {
               this.notify('success', 'Camión actualizado.');
               this.selected = null;
               this.dt.refresh();
               break;
            } else if (data.data.errors) {
               model.errors = data.data.errors;
            } else {
               this.notify('notify', data.message);
               break;
            }
         }

      } else {
         this.notify('warning', response.message);
      }
   }

   async suspend() {

      this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
      var response = await this.svc.get(this.selected.camionId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Suspend, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Suspendiendo...", "Espere mientras se suspende el registro.");
               var data = await this.svc.suspend(response.data.camionId);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Camion suspendido.');
                  this.selected = null;
                  this.dt.refresh();
               } else {
                  this.notify('warning', data.message);
               }
            }
         });
      } else {
         this.notify('warning', response.message);
      }
   }

   async reactivate() {

      this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
      var response = await this.svc.get(this.selected.camionId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Activate, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Activando...", "Espere mientras se activa el registro.");
               var data = await this.svc.activate(response.data.camionId);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Camion activado.');
                  this.selected = null;
                  this.dt.refresh();
               } else {
                  this.notify('warning', data.message);
               }
            }
         });
      } else {
         this.notify('warning', response.message);
      }
   }
}
