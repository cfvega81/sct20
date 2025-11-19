import { DialogController } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject } from "aurelia-framework";
import { PageBase } from "../../components/page-base";
import { BaseGrid } from "../../components/base-grid";
import {
   AureliaGridInstance,
   Formatters,
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import { ComprobantesServices } from "../../services/comprobantes-service";

@autoinject
export class RelacionarViajeCartaporte extends PageBase {
   index = 0;
   cliente: any;
   comprobantes = [];
   viajes = [];
   compGrid: ComprobantesGrid;
   viajGrid: ViajesGrid;
   comprobante: any;
   viaje: any;
   isValid: (() => boolean)[] = [];
   notifyValidationFail: (() => void)[] = [];

   onCompSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;
   onViajeSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;

   constructor(
      ea: EventAggregator,
      public readonly dc: DialogController,
      private readonly svc: ComprobantesServices
   ) {
      super(ea, true);
      this.compGrid = new ComprobantesGrid(null);
      this.viajGrid = new ViajesGrid(null);

      this.isValid.push(this.validateFirstPage);
      this.isValid.push(this.validateSecondPage);
      this.isValid.push(this.validateThirdPage);

      this.notifyValidationFail.push(() => {
         this.notify("warning", "No ha seleccionado comprobante.");
      });
      this.notifyValidationFail.push(() => {
         this.notify("warning", "No ha seleccionado viaje.");
      });
      this.notifyValidationFail.push(() => {
         this.notify("warning", "No ha algo será.");
      });
   }

   validateFirstPage = () => !!this.comprobante;

   validateSecondPage = () => !!this.viaje;

   validateThirdPage = () => true;

   detached() {
      this.compGrid.aureliaGrid.slickGrid.onSelectedRowsChanged.unsubscribe(
         this.onCompSelectedRowsChanged
      );

      this.viajGrid.aureliaGrid.slickGrid.onSelectedRowsChanged.unsubscribe(
         this.onViajeSelectedRowsChanged
      );
   }

   get canBack(): boolean {
      return this.index > 0;
   }

   get canNext(): boolean {
      return this.index <= 2;
   }

   back(): void {
      this.index--;
   }

   next(): void {
      if (this.index === 2) {
         (async () => await this.save())();
         return;
      }
      if (this.isValid[this.index]()) {
         this.index++;
      } else {
         this.notifyValidationFail[this.index]();
      }
   }

   async save() {
      this.confirm({
         confirmLabel: "Confirmación de Operación",
         message: "¿Desea proceder con la relación de viaje y comprobante?",
         onOk: async () => {
            try {
               this.wait(
                  true,
                  "Relacionando viajes",
                  "Espere mientras se relacionan los viajes al comprobante"
               );
               const res = await this.svc.linkTravel({
                  viajeId: this.viaje.contrareciboViajeDetalleId,
                  uuid: this.comprobante.uuid
               });
               if (res.status) {
                  this.success(res.message);
                  this.dc.close(true);
               } else {
                  this.warning(res.message);
               }
            } catch (ex) {
               this.alert(ex);
            } finally {
               this.wait(false);
            }
         },
         onCancel: () => {
            this.warning("El usuario canceló la operación");
         },
      });
   }

   aureliaCompGridReady(aureliaGrid: AureliaGridInstance) {
      const self = this;
      this.compGrid.aureliaGrid = aureliaGrid;
      this.onCompSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {
         data.rows.forEach((index) => {
            const item = self.compGrid.aureliaGrid.slickGrid.getDataItem(index);
            this.comprobante = item;
         });
      };
      this.compGrid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onCompSelectedRowsChanged
      );
   }

   aureliaViajGridReady(aureliaGrid: AureliaGridInstance) {
      const self = this;
      this.viajGrid.aureliaGrid = aureliaGrid;
      this.onViajeSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {
         data.rows.forEach((index) => {
            const item = self.viajGrid.aureliaGrid.slickGrid.getDataItem(index);
            this.viaje = item;
         });
      };
      this.viajGrid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onViajeSelectedRowsChanged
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
            container: "#grid-relacion-viaje-cp-slickgrid-container",
         },
         rowSelectionOptions: {
            selectActiveRow: true,
         },
         treeDataOptions: {
            columnId: "folio",
            parentPropName: "detalle",
            levelPropName: "treeLevel",
         },
      };
   }
}

class ViajesGrid extends BaseGrid {
   initialize() {
      this.columnDefinitions = [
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
            id: "socioRazonSocial",
            name: "Socio",
            field: "socioRazonSocial",
            sortable: true,
         },
         {
            id: "clienteRazonSocial",
            name: "Cliente",
            field: "clienteRazonSocial",
            sortable: true,
         },
         {
            id: "camionNumero",
            name: "Camión",
            field: "camionNumero",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "referencia",
            name: "Referencia",
            field: "referencia",
            sortable: true,
         },
         {
            id: "subtotal",
            name: "Sub-Total",
            field: "subTotal",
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
      ];

      this.options = {
         datasetIdPropertyName: "contrareciboViajeDetalleId",
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         enableCheckboxSelector: true,
         enableFiltering: true,
         enableTreeData: true,
         multiColumnSort: false,
         autoResize: {
            container: "#grid-relacion-viaje-cp-viajes-slickgrid-container",
         },
         rowSelectionOptions: {
            selectActiveRow: true,
         },
         treeDataOptions: {
            columnId: "contrareciboViajeDetalleId",
            parentPropName: "detalle",
            levelPropName: "treeLevel",
         },
      };
   }
}
