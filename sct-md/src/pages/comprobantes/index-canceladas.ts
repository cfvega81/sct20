/* eslint-disable @typescript-eslint/no-this-alias */
import { inject } from "aurelia-dependency-injection";
import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { PLATFORM } from "aurelia-framework";
import { Router } from "aurelia-router";
import { Config, Configuration } from "components/config";
import {
   DataTable_CurrencyConverter,
   DataTable_DateConverter,
   DataTable_PhoneConverter,
   DataTables,
} from "components/data-tables";
import { PageBase } from "components/page-base";
import { PaginatedColumn } from "resources/elements/select-e";
import { ComprobantesServices } from "services/comprobantes-service";
import { Cancelar } from "./cancelar";
import { Ver } from "./ver";
PLATFORM.moduleName("./cancelar");
PLATFORM.moduleName("./ver");

@inject(
   EventAggregator,
   Config,
   DataTables,
   ComprobantesServices,
   Router,
   DialogService
)
export class IndexCanceladas extends PageBase {
   tableId = "facturas-table";
   table: any;
   cfg: Configuration;
   items: Array<any> = [];
   draw = 0;
   columns: Array<PaginatedColumn> = [];
   length = 10;
   lengths = [5, 10, 25, 50, 100];
   selected: any;

   constructor(
      ea: EventAggregator,
      config: Config,
      private dt: DataTables,
      private comprobanteSvc: ComprobantesServices,
      private router: Router,
      private ds: DialogService
   ) {
      super(ea);
      this.cfg = config.get();
      this.items = [];
   }

   attached() {
      this.initTable();
      super.attached();
   }

   initTable() {
      const self = this;
      const dicEstatusText = [
         "cancelado",
         "generado",
         "sustituido",
         "en proceso de cancelación",
         "con error",
      ];
      const dicEstatus = [
         "fa-ban text-danger",
         "fa-check text-success",
         "fa-exchange-alt text-primary",
         "fa-exchange-alt text-warning",
         "fa-times bg-danger text-white",
      ];
      const dicEstatusPago = [
         "fa-times bg-danger text-white",
         "fa-hand-holding-usd text-warning",
         "",
         "fa-ban text-danger",
         "",
      ];
      const dicEstatusPagoText = [
         "con pago con error",
         "y pagado",
         "",
         "con pago cancelado",
         "",
      ];
      const fnRenderFolio = function (data, type, row) {
         return `${row.folio}-${row.serie}`;
      };
      const fnRenderEstatus = function (data, type, row) {
         if (row.estatus < 0 || row.estatus > 3) row.estatus = 4;
         if (row.estatusPago < 0 || row.estatusPago > 4) row.estatusPago = 0;
         if (row.estatus == 0 || row.estatus == 2) row.estatusPago = 4;

         const tooltip = `Comprobante ${dicEstatusText[row.estatus]} ${
            dicEstatusPagoText[row.estatusPago]
         }`;
         const estatus = `<em class='fas ${dicEstatus[row.estatus]}'></em>`;
         const estatusPago = `<em class='fas ${
            dicEstatusPago[row.estatusPago]
         }'></em>`;
         return `<span title='${tooltip}'>${estatus}${estatusPago}</span>`;
      };
      this.dt.init({
         tableId: this.tableId,
         onSelected: function (e, dt, type, indexes) {
            self.selected = dt.rows(indexes).data()[0];
         },
         onDeselected: function () {
            self.selected = null;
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
            ajax: { url: this.cfg.apis.comprobantes.getPaginatedCanceled },
            columns: [
               { name: "folio", data: "folio", render: fnRenderFolio },
               { name: "razonSocial", data: "razonSocial" },
               {
                  name: "fecha",
                  data: "fecha",
                  render: DataTable_DateConverter,
               },
               { name: "atencion", data: "atencion" },
               {
                  name: "telefono",
                  data: "telefono",
                  render: DataTable_PhoneConverter,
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

   deactivate() {
      super.deactivate();
   }

   generate() {
      this.router.navigateToRoute("facturas-generate");
   }

   async cancelar() {
      const win = await this.ds
         .open({ viewModel: Cancelar, model: this.selected.uuid, lock: true })
         .whenClosed();
      if (win.wasCancelled) {
         this.notify("warning", "Acción cancelada");
         return;
      }
      this.selected = null;
      this.dt.refresh();
   }

   async ver() {
      const win = await this.ds
         .open({ viewModel: Ver, model: this.selected.uuid, lock: true })
         .whenClosed();
   }
}
