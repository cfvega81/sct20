/* eslint-disable @typescript-eslint/no-explicit-any */
import { DialogController } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import {
   DataTableConfig,
   DataTable_CurrencyConverter,
   DataTable_DateConverter,
   DataTables,
} from "components/data-tables";
import { ComprobantesServices } from "services/comprobantes-service";
import { NotifyComponent } from "../../components/notify-component";
import { WaitComponent } from "../../components/wait-component";

@autoinject
export class NotasCredito {
   model = {};
   selected = null;
   tableId = "buscador-notas-credito";

   constructor(
      public readonly dc: DialogController,
      private readonly dt: DataTables,
      private readonly cfdiSvc: ComprobantesServices,
      private readonly wait: WaitComponent,
      private readonly notify: NotifyComponent
   ) {}

   activate() {
      this.initialiazeDT();
   }

   initialiazeDT = () => {
      this.dt.init(this.getOptionsDT([]));
   };

   async search() {
      try {
         this.wait.on(
            "Buscando notas de crédito",
            "Espere mientras se realiza la busqueda de las notas de crédito"
         );
         const response = await this.cfdiSvc.buscarNC(this.model);
         if (response.status) {
            this.dt.destroy();
            this.dt.init(this.getOptionsDT(response.data));
            this.notify.info(response.message);
            return;
         }
         this.notify.error(response.message);
      } finally {
         this.wait.off();
      }
   }

   getOptionsDT = (data): DataTableConfig => {
      return {
         tableId: this.tableId,
         onSelected: (_e, d, _t, i) => {
            this.selected = d.rows(i).data()[0];
         },
         onDeselected: () => {
            this.selected = null;
         },
         context: this,
         options: {
            data,
            columnDefs: [
               {
                  targets: [4],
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
                  name: "total",
                  data: "total",
                  render: DataTable_CurrencyConverter,
               },
            ],
         },
      };
   };
}
