/* eslint-disable @typescript-eslint/no-this-alias */
import { autoinject } from "aurelia-dependency-injection";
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
import { CrearNotaCreditoService } from "pages/comprobantes/nota-credito/crear-nota-credito-service";
import { PaginatedColumn } from "resources/elements/select-e";
import { ComprobantesServices } from "services/comprobantes-service";
import { RelacionarViajeCartaporteService } from "./relacionar-viaje-cartaporte/relacionar-viaje-cartaporte-service";
import { Ver } from "./ver";
PLATFORM.moduleName("./ver");

@autoinject
export class Index extends PageBase {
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
      private readonly dt: DataTables,
      private readonly comprobanteSvc: ComprobantesServices,
      private readonly router: Router,
      private readonly ds: DialogService,
      private readonly ncComponent: CrearNotaCreditoService,
      private readonly service: RelacionarViajeCartaporteService
   ) {
      super(ea);
      this.cfg = config.get();
      this.items = [];
   }

   attached() {
      this.wait(true, "Recuperando comprobantes", "Espere por favor...");
      this.initTable();
      super.attached();
      this.wait(false);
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
         "fa-comments-dollar text-warning",
         "fa-comment-dollar text-warning",
         "",
         "",
         "",
      ];
      const dicEstatusPagoText = [
         "con pago con error",
         "y pagado",
         "y pagado parcialmente",
         "no pagado",
         "",
         "",
      ];
      const fnRenderFolio = function (data, type, row) {
         return `${row.folio}-${row.serie}`;
      };
      const fnRenderEstatus = function (data, type, row) {
         if (row.estatus < 0 || row.estatus > 3) row.estatus = 4;
         if (row.estatusPago < 0 || row.estatusPago > 5) row.estatusPago = 0;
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
            if (dt) {
               self.selected = dt.rows(indexes).data()[0];
            }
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
            ajax: { url: this.cfg.apis.comprobantes.getPaginated },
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
            order: [[2, "desc"]],
         },
      });
   }

   async exportar() {
      const request = this.dt.getParameters();
      await this.comprobanteSvc.export(request);
   }

   deactivate() {
      super.deactivate();
   }

   generate() {
      this.router.navigateToRoute("facturas-generate");
   }

   async ver() {
      const win = await this.ds
         .open({ viewModel: Ver, model: this.selected.uuid, lock: true })
         .whenClosed();
      this.dt.refresh();
   }

   async pagar() {
      if (this.selected != null && this.selected.estatusPago == 1) {
         this.notify(
            "warning",
            "El comprobante ya se ha pagado en su totalidad."
         );
         return;
      }
      if (this.selected != null && this.selected.estatus != 1) {
         this.notify(
            "warning",
            "El comprobante no tiene un estatus valido para ser pagada."
         );
         return;
      }
      const id = this.selected ? this.selected.idReceptor : null;
      this.router.navigateToRoute("pagar-facturas", { id });
   }

   async notaCredito() {
      const response = await this.ncComponent.execute(this.selected);
      console.log(response);
   }

   get canCreateNC(): boolean {
      if (!this.selected) {
         return false;
      }
      return this.selected.estatusPago === 3;
   }

   async enlazar() {
      await this.service.execute({});
   }
}
