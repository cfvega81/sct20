import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import {
   AureliaGridInstance,
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "components/flow";
import Enumerable from "linq";
import {
   DatosCartaPorteViaje,
   GenerarCartaPorteModel,
} from "models/comprobantes";
import { ConsultarViajeTipo, ContrarecibosGrid } from "models/viajes";
import { ViajeServices } from "services/viaje-services";

@inject(EventAggregator, ViajeServices)
export class S02SelectionTravel implements IStepFlow<GenerarCartaPorteModel> {
   title = "Selección de viaje";
   name = "s02-selection-travel";
   errorMessage = "No ha seleccionado el viaje a facturar";
   model: GenerarCartaPorteModel;
   subs: Subscription;
   grid: ContrarecibosGrid;
   onSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;
   items: any[] = [];
   selected: DatosCartaPorteViaje;

   constructor(private ea: EventAggregator, private viajeSvc: ViajeServices) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
      this.grid = new ContrarecibosGrid();
      this.fixSizes();
   }

   fixSizes() {
      this.grid.options.multiSelect = false;
      this.grid.options.enableCheckboxSelector = false;
      this.grid.options.rowSelectionOptions.selectActiveRow = true;
      this.grid.columnDefinitions[0].maxWidth = 100;
      this.grid.columnDefinitions[1].maxWidth = 300;
      this.grid.columnDefinitions[2].maxWidth = 100;
      this.grid.columnDefinitions[4].maxWidth = 150;
      this.grid.columnDefinitions[5].maxWidth = 150;
   }

   async init(model: GenerarCartaPorteModel) {
      this.model = model;
      const res = await this.viajeSvc.consultar({
         clienteId: this.model.clienteId,
         tipo: ConsultarViajeTipo.PorContrarecibosPadreHijo,
         contrarecibos: [],
         ordenesTrabajo: [],
      });
      if (!res.status) {
         return;
      }
      if (this.model.viajes && this.model.viajes.length) {
         this.selected = this.model.viajes[0] ?? new DatosCartaPorteViaje();
      } else {
         this.selected = new DatosCartaPorteViaje();
      }
      let id = -1;
      this.items = Enumerable.from(res.data.datos)
         .select((e: any) => {
            let treeLevel = 0;
            if (e.contrareciboViajeId != id) {
               id = e.contrareciboViajeId;
            } else {
               treeLevel = 1;
            }
            return {
               contrareciboViajeDetalleId: e.contrareciboViajeDetalleId,
               contrareciboViajeId: e.contrareciboViajeId,
               folio: `${e.folio} - R:${e.referencia}`,
               socio: `${e.socioRazonSocial} - C:${e.camion} - P:${e.permiso}`,
               cantidad: e.cantidad,
               descripcion: `${e.descripcion} - ${e.descripcionViaje}`,
               precioUnidad: e.precioUnidad,
               subTotal: e.subTotal,
               clienteId: e.clienteId,
               impuestosRetenidos: e.impuestosRetenidos,
               impuestosTrasladados: e.impuestosTrasladados,
               total: e.total,
               camion: e.camion,
               camionId: e.camionId,
               socioId: e.socioId,
               referencia: e.referencia,
               treeLevel,
            };
         })
         .toArray();
   }

   validate(): boolean {
      const sel: DatosCartaPorteViaje = this.model.viajes[0];
      return sel.viajeId != undefined && sel.viajeId > 0;
   }

   next() {
      this.model.viajes = [{ ...this.selected }];
      const rq = new MoveAction<GenerarCartaPorteModel>();
      rq.ver = "2";
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "s03-cfdi-data";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }

   detached() {
      this.subs.dispose();
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.unsubscribe(
         this.onSelectedRowsChanged
      );
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      const self = this;
      this.grid.aureliaGrid = aureliaGrid;
      this.onSelectedRowsChanged = (
         e: SlickEventData,
         data: OnSelectedRowsChangedEventArgs
      ) => {
         data.rows.forEach((index) => {
            const item = self.grid.aureliaGrid.slickGrid.getDataItem(index);
            self.model.cantidad = item.cantidad;
            self.model.producto = item.descripcion;
            self.selected.viajeId = item.contrareciboViajeDetalleId;
            self.selected.viaje = `${item.folio} - ${item.socio} - ${item.descripcion}  `;
            self.selected.viajeModel = item;
            self.selected.camion = item.camion;
            self.selected.camionId = item.camionId;
            self.selected.socio = item.socio;
            self.selected.socioId = item.socioId;
            self.selected.referencia = item.referencia;
         });
      };
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onSelectedRowsChanged
      );
   }
}
