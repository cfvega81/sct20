import { EventAggregator } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import {
   DataTable_CurrencyConverter,
   DataTable_DateConverter,
   DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";
import { VerNotaCreditoService } from "./nota-credito/ver-nota-credito-service";

@autoinject()
export class IndexNotaCredito extends PageBase {
   tableId = "notas-credito-table";
   cfg: Configuration;
   items = [];
   selected: any;

   constructor(
      ea: EventAggregator,
      config: Config,
      private readonly dt: DataTables,
      private readonly verNCService: VerNotaCreditoService
   ) {
      super(ea);
      this.cfg = config.get();
   }

   attached(): void {
      this.initTable();
      super.attached();
   }

   deactivate(): void {
      super.deactivate();
   }

   initTable() {
      const dicEstatusText = ["Inactiva", "Activa"];
      const dicEstatus = ["fa-ban text-danger", "fa-check text-success"];

      const fnRenderEstatus = function (_data, _type, row) {
         const tooltip = `Nota de Crédito ${dicEstatusText[row.estatus]}`;
         const estatus = `<em class='fas ${dicEstatus[row.estatus]}'></em>`;
         return `<span title='${tooltip}'>${estatus}</span>`;
      };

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
                  targets: [4, 5, 6],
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
            ajax: { url: this.cfg.apis.comprobantes.getPaginatedNC },
            columns: [
               { name: "folio", data: "folio" },
               {
                  name: "folioComprobante",
                  data: "folioComprobante",
               },
               {
                  name: "fecha",
                  data: "fecha",
                  render: DataTable_DateConverter,
               },
               {
                  name: "razonSocial",
                  data: "razonSocial",
               },
               {
                  name: "subTotal",
                  data: "subTotal",
                  render: DataTable_CurrencyConverter,
               },
               {
                  name: "total",
                  data: "total",
                  render: DataTable_CurrencyConverter,
               },
               { name: "estatus", data: "estatus", render: fnRenderEstatus },
            ],
         },
      });
   }

   async ver() {
      await this.verNCService.execute(this.selected);
   }
}
