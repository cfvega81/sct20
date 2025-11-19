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
export class Camiones extends PageBase {
   title: string = "Busqueda de camiones";
   okLabel: string = "Aceptar";
   cancelLabel: string = "Cerrar";
   tableId = "table-search-car";
   selected: any;
   cfg: Configuration;
   model: any;
   url: string;

   constructor(
      ea: EventAggregator,
      public dc: DialogController,
      private dt: DataTables,
      config: Config
   ) {
      super(ea, true);
      this.cfg = config.get();
   }

   activate(params) {
      this.model = params;
      var self = this;
      this.url = self.cfg.apis.socio.getTrucks.replace(
         ":id",
         `${self.model.id}`
      );
   }

   initDt() {
      let self = this;
      let config = new DataTableConfig();
      config.context = this;
      config.onSelected = function (e, dt, type, indexes) {
         self.selected = dt.rows(indexes).data()[0];
      };
      config.onDeselected = function (e, dt, type, indexes) {
         self.selected = null;
      };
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
            url: self.url,
         },
         columns: [
            { data: "numero" },
            { data: "placas" },
            { data: "modelo" },
            { data: "claveVehicular" },
         ],
      };
      this.dt.init(config);
   }

   attached = (): void => {
      this.initDt();
      super.attached();
   };
}
