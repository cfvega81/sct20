import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import {
   DataTableConfig,
   DataTableOptions,
   DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController, DataTables, Config)
export class Clientes extends PageBase {
   readonly title = "Busqueda de clientes";
   readonly okLabel = "Aceptar";
   readonly cancelLabel = "Cerrar";
   readonly tableId = "table-search-client";
   selected: any;
   cfg: Configuration;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private dt: DataTables,
      private config: Config
   ) {
      super(ea, true);
      this.cfg = config.get();
   }

   attached = (): void => {
      const self = this;
      const config = new DataTableConfig();
      config.context = this;
      config.onSelected = (e, dt, type, indexes) => {
         this.selected = dt.rows(indexes).data()[0];
      };
      config.onDeselected = (e, dt, type, indexes) => {
         this.selected = null;
      };
      config.onDblClick = (e) => {
         self.selected = self.dt.t.rows(e.target).data()[0];
         self.dc.ok(self.selected);
      }
      config.tableId = this.tableId;
      config.options = new DataTableOptions();
      config.options = {
         columnDefs: [
            {
               targets: "_all",
               visible: true,
               searchable: true,
               orderable: true,
            },
         ],
         ajax: {
            url: this.cfg.apis.cliente.getPaginated,
         },
         columns: [
            { data: "rfc" },
            { data: "razonSocial" },
            { data: "atencion" },
         ],
      };

      this.dt.init(config);
      super.attached();
   }
}
