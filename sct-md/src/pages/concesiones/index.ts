import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { EventAggregator } from 'aurelia-event-aggregator';
import { DataTables } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { PermisoServices } from 'services/permiso-services';
import { DialogService } from 'aurelia-dialog';
import { Edit } from './edit';
import { Suspend } from './suspend';
import { Activate } from './activate';
import { AuthServices } from 'services/auth-services';
import { PLATFORM } from 'aurelia-framework';
const textHelp = require("helps/concesiones.md").default;
PLATFORM.moduleName('./edit');
PLATFORM.moduleName('./suspend');
PLATFORM.moduleName('./activate');

@inject(PermisoServices, DataTables, Router, DialogService, Config, EventAggregator, AuthServices)
export class Index extends PageBase {
   tableId = 'concesiones-table';
   cfg: Configuration;
   paths: Configuration;
   selected: any;

   constructor(private svc: PermisoServices, private dt: DataTables, private router: Router, private ds: DialogService, config: Config, ea: EventAggregator, private authSvc: AuthServices) {
      super(ea);
      this.cfg = config.get();
      this.paths = config.getPaths();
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
               url: this.cfg.apis.permiso.getPaginated
            },
            columns: [
               { data: 'numero' },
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
      this.router.navigateToRoute('concesiones-add');
   }

   async edit() {
      this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
      var response = await this.svc.get(this.selected.permisoId);
      this.wait(false);

      if (response.status) {
         let model = {
            info: response.data,
            errors: null
         };

         while (true) {
            var old_model = model.info.numero;

            let onClose = await this.ds.open({ viewModel: Edit, model: model, lock: true }).whenClosed();
            if (onClose.wasCancelled) {
               break;
            }

            this.wait(true, "Actualizando...", "Espere mientras se actualiza los datos del registro.");

            let message = `Se requiere la aprobación para la actualización de la concesión ${old_model} por ${model.info.numero}`;
            const resauth = await this.authSvc.requestAuthorize({
               url: this.paths.apis.permiso.update,
               message
            })

            if (!resauth.status) {
               this.alert(resauth.message);
               return;
            }

            var data = await this.svc.update(model.info, resauth.data);
            this.wait(false);
            if (data.status) {
               this.notify('success', 'Concesión actualizada.');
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
      var response = await this.svc.get(this.selected.permisoId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Suspend, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Suspendiendo...", "Espere mientras se suspende el registro.");

               let message = `Se requiere la aprobación para la suspension de la concesión ${response.data.numero}`;
               const resauth = await this.authSvc.requestAuthorize({
                  url: this.paths.apis.permiso.update,
                  message
               })

               if (!resauth.status) {
                  this.alert(resauth.message);
                  return;
               }

               var data = await this.svc.suspend(response.data.permisoId, resauth.data);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Concesión suspendida.');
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
      var response = await this.svc.get(this.selected.permisoId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Activate, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Activando...", "Espere mientras se activa el registro.");

               let message = `Se requiere la aprobación para la activación de la concesión ${response.data.numero}`;
               const resauth = await this.authSvc.requestAuthorize({
                  url: this.paths.apis.permiso.update,
                  message
               })

               if (!resauth.status) {
                  this.alert(resauth.message);
                  return;
               }

               var data = await this.svc.activate(response.data.permisoId, resauth.data);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Concesión activada.');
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
