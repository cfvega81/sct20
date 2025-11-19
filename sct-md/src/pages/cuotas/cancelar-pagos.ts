import { CuotaPorPagarModel, CuotaPorCancelarModel } from 'models/cuotas';
import { DialogController, DialogService } from 'aurelia-dialog';
import { EventAggregator } from 'aurelia-event-aggregator';
import { inject } from 'aurelia-framework';
import { PageBase } from "components/page-base";
import { SelectionMode, TableECurrencyFormat, TableEDateFormat, TableEOptions, TableESumAgregate } from 'resources/elements/table-e';
import { CuotaService } from 'services/cuota-service';
import { Motivos } from 'pages/helpers/motivos';

@inject(EventAggregator, DialogController, DialogService, CuotaService)
export class CancelarPagos extends PageBase {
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
      try {
         this.wait(true, 'Espere por favor', 'Obteniendo cuotas pagadas');
         let res = await this.svc.pagadasSocio(this.info.idPago);
         if (res.status == 1) {
            this.items = res.data.map(e => CuotaPorPagarModel.map(e));
         }
         this.options = {
            selectionMode: SelectionMode.Muchos_Renglones,
            columns: [
               {
                  header: "Concesión",
                  size: "col-1 col-sm-2 col-md-1 col-lg-1 col-xl-1",
                  property: "numero"
               },
               {
                  header: "Folio",
                  size: "col-1 col-sm-2 col-md-1 col-lg-1 col-xl-1 text-center",
                  property: "folio"
               },
               {
                  header: "Descripción",
                  size: "col-5 col-sm-2 col-md-4 col-lg-3_5 col-xl-3_5 text-nowrap overflow-hidden",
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
      catch (ex) {
         this.notify('alert', ex);
      }
      finally {
         this.wait(false);
      }
   }

   async ok() {
      let model = {
         info: this.info,
         motivo: null,
      };

      const onClose = await this.ds.open({ viewModel: Motivos, model: { title: 'Motivo de cancelación' }, lock: true }).whenClosed();
      if (!onClose.wasCancelled && onClose.output && onClose.output.length > 20) {
         model.motivo = onClose.output;
         this.dc.ok(model);
      } else {
         this.notify('warning', 'Debe especificar el motivo de cancelación.');
      }
   }

   attached() {

   }
}
