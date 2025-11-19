import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import {
   DataTable_DefaultConverter,
   DataTableConfig,
   DataTableOptions,
   DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController, DataTables, Config)
export class CartaPorteTipoPermiso extends PageBase {
   title = "Busqueda de tipos de permiso (Carta porte)";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   tableId = "table-search-porte-letter-permission-type";
   selected: any;
   cfg: Configuration;
   version: string;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private dt: DataTables,
      private config: Config
   ) {
      super(ea, true);
      this.cfg = config.get();
   }

   activate(params) {
      this.version = params.version;
   }

   attached(): void {
      const self = this;
      const config = new DataTableConfig();
      config.context = this;
      config.onSelected = function (e, dt, type, indexes) {
         self.selected = dt.rows(indexes).data()[0];
      };
      config.onDeselected = function (e, dt, type, indexes) {
         self.selected = null;
      };
      config.onDblClick = (e) => {
         self.selected = self.dt.t.rows(e.target).data()[0];
         self.dc.ok(self.selected);
      };
      config.tableId = this.tableId;
      config.options = new DataTableOptions();
      config.onprerequest = (e, setting, data) => {
         data.columns[2].search.value = "01";
      };
      config.onloadcomplete = DataTable_DefaultConverter;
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
            url: `${this.cfg.apis.fe.getPaginated}/port/${this.version}/perm`,
         },
         columns: [
            { data: "code" },
            { data: "name" },
            { data: "transportCode" },
         ],
      };

      this.dt.init(config);
      super.attached();
   }
}
