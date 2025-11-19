import { inject } from 'aurelia-dependency-injection';
import { DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { PLATFORM } from 'aurelia-framework';
import { Router } from 'aurelia-router';
import { Config, Configuration } from 'components/config';
import { DataTables } from "components/data-tables";
import { PageBase } from 'components/page-base';
import * as momentLoad from 'moment';
import { AuthServices } from 'services/auth-services';
import { SocioServices } from 'services/socio-services';
import { Utilities } from '../../components/utilities';
import { Activate } from './activate';
import { Camiones } from './camiones';
import { Edit } from './edit';
import { Permisos } from './permisos';
import { Suspend } from './suspend';
import { Tasks } from './tasks';
const textHelp = require("helps/socios.md").default;
const moment = momentLoad.default;
PLATFORM.moduleName('./edit');
PLATFORM.moduleName('./suspend');
PLATFORM.moduleName('./activate');
PLATFORM.moduleName('./permisos');
PLATFORM.moduleName('./camiones');
PLATFORM.moduleName('./tasks');

@inject(DataTables, Router, SocioServices, DialogService, Config, EventAggregator, AuthServices)
export class Index extends PageBase {
   tableId = 'socios-table';
   cfg: Configuration;
   paths: Configuration;
   selected: any;

   constructor(private dt: DataTables, private router: Router, private svc: SocioServices, private ds: DialogService, config: Config, ea: EventAggregator, private authSvc: AuthServices) {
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
      const _self = this;
      this.dt.init({
         tableId: this.tableId,
         onSelected: function (e, dt, type, indexes) {
            _self.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: function (e, dt, type, indexes) {
            _self.selected = null;
         },
         context: this,
         options: {
            columnDefs: [
               { targets: [3, 4], visible: true, searchable: false, orderable: false },
               { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
               url: this.cfg.apis.socio.getPaginated
            },
            columns: [
               { data: 'razonSocial' },
               { data: 'rfc' },
               { data: 'telefono' },
               { data: 'numPermisos' },
               { data: 'numCamiones' },
               {
                  data: 'estatus', name: 'email', render: function (data, type) {
                     if (type === "display") {
                        const title = data ? 'Activo' : 'Suspendido';
                        const className = data ? 'check-circle text-success' : 'ban text-danger';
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
      this.router.navigateToRoute('socios-add');
   }

   async edit() {
      this.wait(true, "Obteniendo información", "Espere mientras se obtiene la información del registro seleccionado.");
      const response = await this.svc.get(this.selected.socioId);
      this.wait(false);

      if (response.status) {
         response.data.fechaNacimiento = moment(response.data.fechaNacimiento).toDate();
         const model = {
            info: response.data,
            errors: null
         };

         while (true) {
            const onClose = await this.ds.open({ viewModel: Edit, model: model, lock: true }).whenClosed();
            if (onClose.wasCancelled) {
               this.selected = null;
               this.dt.refresh();
               break;
            }

            this.wait(true, "Actualizando...", "Espere mientras se actualiza los datos del registro.");

            const info = Utilities.normalizeObject(model.info, 'eMail', 'tokenCreate', 'lastTokenUpdate');
            const data = await this.svc.update(info);
            this.wait(false);
            if (data.status) {
               this.notify('success', 'Socio actualizado.');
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
      const response = await this.svc.get(this.selected.socioId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Suspend, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Suspendiendo...", "Espere mientras se suspende el registro.");
               const data = await this.svc.suspend(response.data.socioId);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Socio suspendido.');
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
      const response = await this.svc.get(this.selected.socioId);
      this.wait(false);

      if (response.status) {
         this.ds.open({ viewModel: Activate, model: response.data, lock: true }).whenClosed(async dialog => {
            if (!dialog.wasCancelled) {
               this.wait(true, "Activando...", "Espere mientras se activa el registro.");
               const data = await this.svc.activate(response.data.socioId);
               this.wait(false);

               if (data.status) {
                  this.notify('success', 'Socio activado.');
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

   async permisos() {
      const model = {
         socio: this.selected,
         misPermisos: [],
         token: null,
         url: this.paths.apis.socio.saveConcessions
      };
      await this.ds.open({ viewModel: Permisos, model, lock: true }).whenClosed();
      this.dt.refresh();
      this.selected = null;
   }

   async camiones() {
      const model = {
         socio: this.selected,
         misCamiones: []
      };
      if (this.selected.numPermisos == 0) {
         this.notify("warning", "No puede asignar camiones ya que no cuenta con concesiones.");
      } else {
         await this.ds.open({ viewModel: Camiones, model, lock: true }).whenClosed();
         this.dt.refresh();
      }
   }

   async tasks() {
      const dr = await this.ds.open({ viewModel: Tasks, model: this.selected, lock: true }).whenClosed();
   }

   async descargarRFCs() {
      const res = await this.svc.descargarRFCs();
   }
}
