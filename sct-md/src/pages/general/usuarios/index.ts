PLATFORM.moduleName("./edit");
PLATFORM.moduleName("./suspend");
PLATFORM.moduleName("./activate");
import { autoinject } from "aurelia-dependency-injection";
import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM } from "aurelia-framework";
import { Router } from "aurelia-router";
import { Config, Configuration } from "components/config";
import { DataTables } from "components/data-tables";
import { EmployeeServices } from "services/employee-services";
import RestaurarPassService from "../../auth/components/restaurar-pass-service";
import { Activate } from "./activate";
import { Edit } from "./edit";
import { Suspend } from "./suspend";
const textHelp = require("helps/users.md").default;

@autoinject
export class Index {
   tableId = "usuarios-table";
   cfg: Configuration;
   data = [];
   selected: any;

   constructor(
      private router: Router,
      private dt: DataTables,
      private ds: DialogService,
      private ea: EventAggregator,
      private emplSvc: EmployeeServices,
      private restaurar: RestaurarPassService,
      config: Config
   ) {
      this.cfg = config.get();
   }

   wait(state: boolean, title?: string, comment?: string) {
      this.ea.publish("wait", {
         isVisible: state,
         title,
         comment,
      });
   }

   activate() {
      this.ea.publish("show-help", { textHelp: textHelp });
   }

   deactivate() {
      this.ea.publish("destroy-help");
   }

   attached() {
      const self = this;
      this.dt.init({
         onSelected: function (e, dt, type, indexes) {
            self.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: function (e, dt, type, indexes) {
            self.selected = null;
         },
         tableId: this.tableId,
         context: this,
         options: {
            columnDefs: [
               {
                  targets: "_all",
                  visible: true,
                  searchable: true,
                  orderable: true,
               },
            ],
            ajax: {
               url: this.cfg.apis.employee.getPaginated,
            },
            columns: [
               { data: "email", name: "email" },
               { data: "firstname", name: "firstname" },
               { data: "lastnameF", name: "lastnameF" },
               { data: "lastnameM", name: "lastnameM" },
               { data: "phone", name: "phone" },
               {
                  data: "status",
                  name: "email",
                  render: function (data, type) {
                     if (type === "display") {
                        const title = data ? "Activo" : "Suspendido";
                        const className = data
                           ? "check-circle text-success"
                           : "ban text-danger";
                        return `<em class='fas fa-fw fa-${className}' title="${title}"></em>`;
                     }
                     return data;
                  },
               },
            ],
         },
      });
   }

   add() {
      this.router.navigateToRoute("usuarios-add");
   }

   async edit() {
      const ctx = this;

      this.wait(
         true,
         "Obteniendo información",
         "Espere mientras se obtiene la información del empleado seleccionado."
      );
      const response = await this.emplSvc.getByEmail(this.selected.email);
      this.wait(false);

      if (response.status) {
         const model = {
            info: response.data,
            errors: null,
         };

         while (true) {
            const onClose = await this.ds
               .open({ viewModel: Edit, model: model, lock: true })
               .whenClosed();
            if (onClose.wasCancelled) {
               break;
            }

            ctx.wait(
               true,
               "Actualizando...",
               "Espere mientras se actualiza los datos del empleado."
            );
            const data = await ctx.emplSvc.update(model.info);
            ctx.wait(false);
            if (data.status) {
               ctx.ea.publish("notify", {
                  type: "success",
                  message: "Empleado actualizado.",
               });
               ctx.selected = null;
               ctx.dt.refresh();
               break;
            } else if (data.data.errors) {
               model.errors = data.data.errors;
            } else {
               ctx.ea.publish("notify", {
                  type: "warning",
                  message: data.message,
               });
               break;
            }
         }
      } else {
         this.ea.publish("notify", {
            type: "warning",
            message: response.message,
         });
      }
   }

   async suspend() {
      const ctx = this;

      this.wait(
         true,
         "Obteniendo información",
         "Espere mientras se obtiene la información del empleado seleccionado."
      );
      const response = await this.emplSvc.getByEmail(this.selected.email);
      this.wait(false);

      if (response.status) {
         const data2 = response.data;
         this.ds
            .open({ viewModel: Suspend, model: data2, lock: true })
            .whenClosed(async (dialog) => {
               if (!dialog.wasCancelled) {
                  ctx.wait(
                     true,
                     "Suspendiendo...",
                     "Espere mientras se suspende el empleado."
                  );
                  const data = await ctx.emplSvc.suspend(data2.userId);
                  ctx.wait(false);

                  if (data.status) {
                     ctx.ea.publish("notify", {
                        type: "success",
                        message: "Empleado suspendido.",
                     });
                     ctx.selected = null;
                     ctx.dt.refresh();
                  } else {
                     ctx.ea.publish("notify", {
                        type: "warning",
                        message: data.message,
                     });
                  }
               }
            });
      } else {
         this.ea.publish("notify", {
            type: "warning",
            message: response.message,
         });
      }
   }

   async reactivate() {
      const ctx = this;

      this.wait(
         true,
         "Obteniendo información",
         "Espere mientras se obtiene la información del empleado seleccionado."
      );
      const response = await this.emplSvc.getByEmail(this.selected.email);
      this.wait(false);

      if (response.status) {
         const data2 = response.data;
         this.ds
            .open({ viewModel: Activate, model: data2, lock: true })
            .whenClosed(async (dialog) => {
               if (!dialog.wasCancelled) {
                  ctx.wait(
                     true,
                     "Activando...",
                     "Espere mientras se activa el empleado."
                  );
                  const data = await ctx.emplSvc.activate(data2.userId);
                  ctx.wait(false);

                  if (data.status) {
                     ctx.ea.publish("notify", {
                        type: "success",
                        message: "Empleado activado.",
                     });
                     ctx.selected = null;
                     ctx.dt.refresh();
                  } else {
                     ctx.ea.publish("notify", {
                        type: "warning",
                        message: data.message,
                     });
                  }
               }
            });
      } else {
         this.ea.publish("notify", {
            type: "warning",
            message: response.message,
         });
      }
   }

   async restore() {
      await this.restaurar.execute(this.selected);
   }

   onError(error) {
      this.ea.publish("notify", {
         type: "error",
         message: error.statusText,
      });
   }
}
