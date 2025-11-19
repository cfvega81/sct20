import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { DataTable_DateTimeStampConverter, DataTables } from "components/data-tables";
import { PageBase } from "components/page-base";
import { VerMonitorCancelacionDetalle } from "./monitor-cancelaciones/ver-monitor-cancelacion-detalle";

@autoinject()
export class IndexMonitorCancelaciones extends PageBase {
   tableId = "monitor-cancelaciones";
   cfg: Configuration;
   items = [];
   selected: any;

   constructor(
      ea: EventAggregator,
      config: Config,
      private readonly dt: DataTables,
      private detalle: VerMonitorCancelacionDetalle
   ) {
      super(ea);
      this.cfg = config.get();
      this.items = [];
   }

   attached(): void {
      this.initTable();
      super.attached();
   }

   deactivate(): void {
      super.deactivate();
   }

   initTable() {
      this.dt.init({
         tableId: this.tableId,
         onSelected: (_e, dt, _type, indexes) => {
            this.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: () => {
            this.selected = null;
         },
         context: this,
         options: {
            columnDefs: [
               {
                  targets: [6],
                  visible: true,
                  searchable: false,
                  orderable: false,
               },
               {
                  targets: "_all",
                  visible: true,
                  searchable: true,
                  orderable: true,
               },
            ],
            order: [[0, "desc"]],
            ajax: { url: this.cfg.apis.comprobantes.getMonitorCancellation },
            columns: [
               { name: "folio", data: "folio" },
               {
                  name: "razonSocial",
                  data: "razonSocial",
               },
               {
                  name: "rfc",
                  data: "rfc",
               },
               {
                  name: "estatus",
                  data: "estatus",
               },
               {
                  name: "mensaje",
                  data: "mensaje",
               },
               {
                  name: "fecha",
                  data: "fecha",
                  render: DataTable_DateTimeStampConverter('fecha', 'hora'),
               },
               { name: "eventos", data: "eventos" },
            ],
         },
      });
   }

   async ver() {
      const response = await this.detalle.execute(this.selected);
      this.dt.refreshUrl(this.cfg.apis.comprobantes.getMonitorCancellation);
   }
}
