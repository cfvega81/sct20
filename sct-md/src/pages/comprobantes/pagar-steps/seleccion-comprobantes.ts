/* eslint-disable @typescript-eslint/no-this-alias */
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import {
   AureliaGridInstance,
   Formatters,
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import { BaseGrid } from "components/base-grid";
import { FlowConstants, IStepFlow, MoveAction } from "components/flow";
import { PagarComprobanteModel } from "models/comprobantes";
import { BuscarComprobanteResponse } from "resources/elements/busqueda-comprobantes";

@inject(EventAggregator)
export class SeleccionComprobantes implements IStepFlow<PagarComprobanteModel> {
   name = "seleccion-comprobantes";
   errorMessage = "Debe seleccionar por lo menos un comprobante.";
   model: PagarComprobanteModel;
   subs: Subscription;
   grid: ComprobantesGrid;
   items: BuscarComprobanteResponse[] = [];
   onSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;

   constructor(private readonly ea: EventAggregator) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      ea.publish(FlowConstants.REGISTER, { flow: this });
      this.grid = new ComprobantesGrid(null);
   }

   detached() {
      this.subs.dispose();
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.unsubscribe(
         this.onSelectedRowsChanged
      );
   }

   validate(): boolean {
      return this.model.resumen.comprobantes.length > 0;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
      this.model.resumen.aPagar = [];
      this.items = [];
   }

   next() {
      this.model.distribuciones = [];
      this.model.pagos = [];
      const rq = new MoveAction<PagarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "registro-pagos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      const self = this;
      this.grid.aureliaGrid = aureliaGrid;
      this.onSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {
         self.model.resumen.aPagar = [];
         self.model.resumen.comprobantes = [];
         data.rows.forEach((index) => {
            const item = self.grid.aureliaGrid.slickGrid.getDataItem(index);
            self.model.resumen.aPagar.push(item.folio);
            self.model.resumen.comprobantes.push(item);
         });
      };
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onSelectedRowsChanged
      );
   }
}

class ComprobantesGrid extends BaseGrid {
   initialize() {
      this.columnDefinitions = [
         {
            id: "uuid",
            name: "UUID",
            field: "uuid",
            sortable: true,
            minWidth: 100,
         },
         {
            id: "folio",
            name: "Folio",
            field: "folio",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "fecha",
            name: "Fecha",
            field: "fecha",
            minWidth: 100,
            maxWidth: 100,
            formatter: Formatters.dateIso,
         },
         {
            id: "subtot",
            name: "Sub-Total",
            field: "subTotal",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "impTra",
            name: "Imp. Tra.",
            field: "impuestosTrasladados",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "impRet",
            name: "Imp. Ret.",
            field: "impuestosRetenidos",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "total",
            name: "Total",
            field: "total",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "porPagar",
            name: "Por Pagar",
            field: "porPagar",
            formatter: this.monedaFormatter,
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
      ];

      this.options = {
         datasetIdPropertyName: "uuid",
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         enableCheckboxSelector: true,
         enableFiltering: true,
         enableTreeData: true,
         multiColumnSort: false,
         autoResize: {
            container: "#grid-comprobantes-slickgrid-container",
         },
         rowSelectionOptions: {
            selectActiveRow: false,
         },
         treeDataOptions: {
            columnId: "folio",
            parentPropName: "detalle",
            levelPropName: "treeLevel",
         },
      };
   }
}
