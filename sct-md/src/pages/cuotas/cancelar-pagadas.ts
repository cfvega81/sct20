import { CuotaPorPagarModel, CuotaPorCancelarModel } from 'models/cuotas';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-framework';
import { PageBase } from "components/page-base";
import { SelectionMode, TableECurrencyFormat, TableEDateFormat, TableEOptions, TableESumAgregate } from 'resources/elements/table-e';
import { CuotaService } from 'services/cuota-service';
import { Motivos } from 'pages/helpers/motivos';
import Enumerable from 'linq';

@inject(EventAggregator, DialogController, DialogService, CuotaService)
export class CancelarPagadas extends PageBase {
   tableId = "cancelar-cuotas";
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
      let res = await this.svc.pagadasSocio(this.info.idPago);
      if (res.status == 1) {
         this.items = res.data.map(e => CuotaPorPagarModel.map(e));
      }
      this.options = {
         selectionMode: SelectionMode.Muchos_Renglones,
         columns: [
            {
               header: "Concesión",
               size: "col-1 col-sm-1 col-md-1 col-lg-1 col-xl-1",
               property: "numero"
            },
            {
               header: "Descripción",
               size: "col-6 col-sm-2 col-md-4_5 col-lg-4_5 col-xl-4_5 text-nowrap overflow-hidden",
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

   selectAll() {
      this.setAll(true);
   }

   selectNone() {
      this.setAll(false);
   }

   setAll(value: boolean) {
      this.items.forEach(item => {
         item["selected"] = value;
      });
   }

   payAll() {
      this.selectAll();
   }

   payNone() {
      this.selectNone();
   }

   async ok() {
      let model = {
         info: this.info,
         items: []
      };

      const query = Enumerable.from(this.items)
         .where((item: CuotaPorPagarModel, ndx: number) => item["selected"]);

      if (!query.any()) {
         this.notify('warning', 'Debe seleccionar por lo menos una cuota para cancelar.');
         return;
      }

      const onClose = await this.ds.open({ viewModel: Motivos, model: { title: 'Motivo de cancelación' }, lock: true }).whenClosed();
      if (!onClose.wasCancelled && onClose.output && onClose.output.length > 20) {
         model.items = query
            .select((item: CuotaPorPagarModel, ndx: number) => {
               var info = new CuotaPorCancelarModel();
               info.cuotaId = item.cuotaId;
               info.motivo = onClose.output;
               return info;
            })
            .toArray();

         this.dc.ok(model);
      } else {
         this.notify('warning', 'Debe especificar el motivo de cancelación.');
      }
   }

   attached() {

   }
}
