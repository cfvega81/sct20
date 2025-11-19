import { CuotaPorPagarModel } from 'models/cuotas';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-framework';
import { PageBase } from "components/page-base";
import { TableECurrencyFormat, TableEDateFormat, TableEOptions, TableESumAgregate } from 'resources/elements/table-e';
import { CuotaService } from 'services/cuota-service';

@inject(EventAggregator, DialogController, DialogService, CuotaService)
export class VerCanceladas extends PageBase {
   tableId = "pago-cuotas";
   options: TableEOptions;
   items: Array<CuotaPorPagarModel>;
   info: any;

   constructor(ea: EventAggregator, private dc: DialogController, private ds: DialogService, private svc: CuotaService) {
      super(ea, true);
   }

   activate(data) {
      this.info = data.info;
      (async () => {
         await this.init();
      })();
   }

   async init() {
      let res = await this.svc.canceladasSocio(this.info.socioId);
      if (res.status == 1) {
         this.items = res.data.map(e => CuotaPorPagarModel.map(e));
      }
      this.options = {
         columns: [
            {
               header: "Concesión",
               size: "col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1",
               property: "numero"
            },
            {
               header: "Cuota",
               size: "col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1",
               property: "folio"
            },
            {
               header: "Descripción",
               size: "col-5 col-sm-1 col-md-3_5 col-lg-3_5 col-xl-3_5 text-nowrap overflow-hidden",
               shake: true,
               property: "concepto"
            },
            {
               header: "Fecha",
               size: "col-1 col-sm-2 col-md-2 col-lg-2 col-xl-2 text-center",
               property: "fecha",
               render: TableEDateFormat,
               format: "DD-MM-YYYY"
            },
            {
               header: "Importe",
               size: "col-1 col-sm-1 col-md-2 col-lg-1_5 col-xl-1_5 text-right",
               property: "importe",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat
            },
            {
               header: "Pagado",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "pagado",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat
            },
            {
               header: "Descuento",
               size: "col-1 col-sm-1 col-md-1 col-lg-1_5 col-xl-1_5 text-right",
               property: "descuento",
               agregate: TableESumAgregate,
               render: TableECurrencyFormat
            }
         ]
      }
   }
}
