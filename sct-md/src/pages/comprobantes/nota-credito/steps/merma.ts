/* eslint-disable @typescript-eslint/no-explicit-any */
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { autoinject, observable } from "aurelia-framework";
import { AureliaGridInstance, Formatters } from "aurelia-slickgrid";
import { BaseGrid } from "components/base-grid";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import { NotifyComponent } from "components/notify-component";
import { WaitComponent } from "components/wait-component";
import { GenerarNotaCreditoModel } from "models/comprobantes";
import moment from "moment";
import numeral from "numeral";
import { ComprobantesServices } from "services/comprobantes-service";
import { ViajeConfigServices } from "../../../../utility-services/viaje-config-services";
import { AgregarNotaCreditoDetalleService } from "../addons/agregar-nota-credito-detalle-service";

@autoinject
export class Merma implements IStepFlow<GenerarNotaCreditoModel> {
   name = "merma";
   errorMessage: string;
   grid: NotaCreditoGrid;
   model: GenerarNotaCreditoModel;
   subs: Subscription;
   data: any;
   show = false;

   @observable calcularImpuestos = true;
   @observable excluirRetención = false;

   constructor(
      private readonly ea: EventAggregator,
      private readonly comprobanteSvc: ComprobantesServices,
      private readonly viajeConfig: ViajeConfigServices,
      private readonly addNC: AgregarNotaCreditoDetalleService,
      private readonly wait: WaitComponent,
      private readonly notify: NotifyComponent
   ) {
      this.subs = this.ea.subscribe(
         `${FlowConstants.STEP}:${this.name}`,
         this.init
      );
      const rq = new RegisterAction<GenerarNotaCreditoModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
      this.grid = new NotaCreditoGrid([
         (e, args) => {
            this.model.informacion.detalle.splice(args.row, 1);
            this.grid.aureliaGrid.dataView.refresh();
            this.recalculateTotal();
         },
      ]);
      (async () => await this.viajeConfig.init())();
   }

   calcularImpuestosChanged() {
      this.calcular();
   }
   excluirRetenciónChanged() {
      this.calcular();
   }

   calcular() {
      if (this.model && this.model.informacion.subTotal) {
         const result = this.viajeConfig.calcular({
            importe: this.model.informacion.subTotal,
            calcularImpuestos: this.calcularImpuestos,
            excluirRetencion: this.excluirRetención,
         });
         this.model.informacion.calcularImpuestos = this.calcularImpuestos;
         this.model.informacion.excluirRetenciones = this.excluirRetención;
         this.model.informacion.retenciones = result.retenciones;
         this.model.informacion.traslados = result.traslados;
         this.model.informacion.total = result.total;
      }
   }

   //#region harina de otro costal
   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.grid.aureliaGrid = aureliaGrid;
   }

   async agregar() {
      const response = await this.addNC.execute();
      if (response) {
         this.model.informacion.detalle.push(response);
         this.recalculateTotal();
         this.grid.aureliaGrid.dataView.refresh();
      }
   }

   recalculateTotal() {
      let importe = 0;
      this.model.informacion.detalle.map((item) => {
         importe = numeral(importe).add(item.importe).value();
      });
      this.model.informacion.subTotal = importe;
      this.calcular();
   }
   //#endregion

   async init(model: GenerarNotaCreditoModel) {
      this.model = model;
      this.wait.on(
         "Recuperando información de comprobante",
         "Espere por favor..."
      );
      try {
         const res = await this.comprobanteSvc.getDetail(
            this.model.comprobante.uuid
         );
         if (!res.status) {
            this.notify.warning(res.message);
            return;
         }
         this.data = res.data;
         this.model.informacion.uuid = this.model.comprobante.uuid;
         this.model.informacion.clienteId = this.model.comprobante.idReceptor;
         this.model.informacion.fechaGeneracion = moment().toDate();
         this.model.informacion.horaGeneracion = moment().toDate();
      } catch (error) {
         this.notify.error(error);
      }
      this.wait.off();
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      const canNext = this.model.informacion.detalle?.length > 0;
      if (!canNext) {
         this.errorMessage =
            "Debe agregar por lo menos un concepto para la nota de crédito.";
      }

      const canPay =
         this.model.informacion.total <= this.data.comprobante.total;
      if (!canPay) {
         this.errorMessage =
            "El descuento por merma no puede ser mayor que el total de la factura.";
      }
      return canNext && canPay;
   }

   next() {
      const rq = new MoveAction<GenerarNotaCreditoModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "datos";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   toggleConfig(state: boolean) {
      this.show = state;
   }
}

class NotaCreditoGrid extends BaseGrid {
   initialize() {
      const onDelete: (e: any, arg: any) => void = this.args[0];
      this.columnDefinitions = [
         {
            id: "delete",
            field: "id",
            excludeFromColumnPicker: true,
            excludeFromGridMenu: true,
            excludeFromHeaderMenu: true,
            formatter: Formatters.deleteIcon,
            minWidth: 30,
            maxWidth: 30,
            onCellClick: (_e: Event, args: any) => {
               onDelete(_e, args);
            },
         },
         {
            id: "descripcion",
            cssClass: "",
            name: "Descripción",
            field: "descripcion",
            sortable: true,
            minWidth: 100,
         },
         {
            id: "importe",
            name: "Importe",
            field: "importe",
            formatter: Formatters.multiple,
            params: {
               formatters: [Formatters.complexObject, Formatters.dollar],
            },
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
      ];
      this.options = {
         enableAutoResize: true,
         enableCellNavigation: true,
         enableRowSelection: true,
         autoResize: {
            container: "#grid-notas-credito-detalle-container",
            bottomPadding: 150,
            resizeDetection: "container",
            applyResizeToContainer: true,
         },
         rowSelectionOptions: {
            selectActiveRow: true,
         },
         multiSelect: false,
      };
   }
}
