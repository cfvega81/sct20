/* eslint-disable @typescript-eslint/no-this-alias */
import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import {
   AureliaGridInstance,
   Formatters,
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import { BaseGrid } from "components/base-grid";
import { FlowConstants, IStepFlow, MoveAction } from "components/flow";
import Enumerable from "linq";
import * as math from "mathjs";
import { PagarComprobanteModel, RegistroPagoModel } from "models/comprobantes";
import numeral from "numeral";
import { RegistrarPago } from "../components/registrar-pago";

@inject(EventAggregator, Router, DialogService)
export class RegistroPagos implements IStepFlow<PagarComprobanteModel> {
   title = "Registrar los pagos del cliente";
   name = "registro-pagos";
   errorMessage = "Debe registrar por lo menos un pago.";
   model: PagarComprobanteModel;
   subs: Subscription;
   items: RegistroPagoModel[] = [];
   grid: RegistroPagosGrid;
   onSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;

   constructor(
      private readonly ea: EventAggregator,
      _router: Router,
      private readonly ds: DialogService
   ) {
      const self = this;
      this.grid = new RegistroPagosGrid([
         (_e, a) => {
            setTimeout(() => {
               self.items.splice(a.row, 1);
               self.grid.aureliaGrid.dataView.refresh();
            }, 0);
         },
      ]);
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      ea.publish(FlowConstants.REGISTER, {
         flow: this,
      });
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      this.errorMessage = "Debe registrar por lo menos un pago.";
      this.model.pagos = this.items;
      if (this.saldoTotal < 0) {
         this.errorMessage =
            "El pagos registrados no pueden ser mayor que el saldo a pagar";
         return false;
      }
      return this.model.pagos.length > 0;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
      this.items = [];
      if (this.model.pagos) {
         this.items = this.model.pagos;
      }
   }

   get saldoTotal(): number {
      const comprobantes = (
         (this.model || { resumen: {} }).resumen || { comprobantes: [] }
      ).comprobantes;

      let _acumulado = 0;
      Enumerable.from(comprobantes)
         .select((e) => {
            _acumulado = numeral(_acumulado).add(e.porPagar).value();
         })
         .count();
      const porPagar = _acumulado;

      _acumulado = 0;
      Enumerable.from(this.items)
         .select((e) => {
            _acumulado = numeral(_acumulado).add(e.cantidad).value();
         })
         .count();
      const pagado = _acumulado;

      if (
         pagado > porPagar &&
         math.round(porPagar, 2) - math.round(pagado, 2) === 0
      ) {
         const diferencia = numeral(pagado).subtract(porPagar).value();
         this.items[0].cantidad = numeral(this.items[0].cantidad)
            .subtract(diferencia)
            .value();
      }
      if (
         pagado < porPagar &&
         math.round(porPagar, 2) - math.round(pagado, 2) === 0
      ) {
         const diferencia = numeral(porPagar).subtract(pagado).value();
         this.items[0].cantidad = numeral(this.items[0].cantidad)
            .add(diferencia)
            .value();
      }
      return math.round(porPagar, 2) - math.round(pagado, 2);
   }

   next() {
      this.model.distribuciones = [];
      const rq = new MoveAction<PagarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "distribucion-pagos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.grid.aureliaGrid = aureliaGrid;
      this.onSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {
         // eslint-disable-next-line @typescript-eslint/no-empty-function
         data.rows.forEach((_index) => {});
      };
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onSelectedRowsChanged
      );
   }

   async registrarPago() {
      const res = await this.ds
         .open({ viewModel: RegistrarPago, model: { total: this.saldoTotal } })
         .whenClosed();
      if (res.wasCancelled) {
         return;
      }
      const q = Enumerable.from(this.items).where(
         (e: any) => e.referencia === res.output.referencia
      );

      if (q.any()) {
         this.ea.publish("notify", {
            type: "warning",
            message: `Ya existe un pago con la referencia ${res.output.referencia}`,
         });
         return;
      }

      this.items.push(res.output);
      this.grid.aureliaGrid.dataView.refresh();
   }
}

class RegistroPagosGrid extends BaseGrid {
   initialize() {
      this.columnDefinitions = [
         this.deleteCommand("referencia", this.args[0]),
         {
            id: "fecha_pago",
            name: "Fecha",
            field: "fechaPago",
            formatter: Formatters.dateIso,
            sortable: true,
            minWidth: 100,
         },
         {
            id: "referencia",
            name: "Referencia",
            field: "referencia",
            sortable: true,
            minWidth: 100,
         },
         {
            id: "cantidad",
            name: "Cantidad",
            field: "cantidad",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "formaDePago",
            name: "Forma de Pago",
            field: "formaDePago.name",
            formatter: Formatters.complexObject,
            sortable: true,
            minWidth: 100,
         },
      ];

      this.options = {
         datasetIdPropertyName: "referencia",
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         enableCheckboxSelector: true,
         enableFiltering: true,
         multiColumnSort: false,
         autoResize: {
            container: "#grid-registro-pagos-cliente-container",
         },
         rowSelectionOptions: {
            selectActiveRow: false,
         },
      };
   }
}
