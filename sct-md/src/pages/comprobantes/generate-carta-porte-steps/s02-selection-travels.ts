import { autoinject } from "aurelia-framework";
import {
   FlowConstants,
   IStepFlow,
   MoveAction,
   RegisterAction,
} from "../../../components/flow";
import {
   DatoCartaPorteAutotransporte,
   DatoCartaPorteMercancia,
   DatosCartaPorteViaje,
   GenerarCartaPorteModel,
} from "../../../models/comprobantes";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import {
   ConsultarViajeTipo,
   ContrarecibosMultiGrid,
} from "../../../models/viajes";
import {
   AureliaGridInstance,
   OnSelectedRowsChangedEventArgs,
   SlickEventData,
} from "aurelia-slickgrid";
import { ViajeServices } from "../../../services/viaje-services";
import Enumerable from "linq";
import { AddQuantityMerchaMulti } from "./components/add-quantity-mercha-multi";
import { NotifyComponent } from "../../../components/notify-component";
import { DialogService } from "aurelia-dialog";

@autoinject
export class s02SelectionTravels implements IStepFlow<GenerarCartaPorteModel> {
   title = "Selección de viajes";
   name = "s02-selection-travels";
   errorMessage = "No ha seleccionado ningun viaje.";
   model: GenerarCartaPorteModel;
   subs: Subscription;
   grid: ContrarecibosMultiGrid;
   onSelectedRowsChanged: (
      e: SlickEventData,
      data: OnSelectedRowsChangedEventArgs
   ) => void;
   items: any[] = [];
   selecteds: DatosCartaPorteViaje[] = [];

   constructor(
      private ea: EventAggregator,
      private viajeSvc: ViajeServices,
      private notify: NotifyComponent,
      private ds: DialogService
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      const rq = new RegisterAction<GenerarCartaPorteModel>();
      rq.flow = this;
      ea.publish(FlowConstants.REGISTER, rq);
      this.grid = new ContrarecibosMultiGrid();
      this.fixSizes();
   }

   fixSizes() {
      this.grid.columnDefinitions[0].maxWidth = 20;
      this.grid.columnDefinitions[1].maxWidth = 200;
      this.grid.columnDefinitions[2].maxWidth = 300;
      this.grid.columnDefinitions[4].maxWidth = 100;
      this.grid.columnDefinitions[5].maxWidth = 150;
      this.grid.columnDefinitions[6].maxWidth = 150;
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
      this.selecteds = this.model.viajes = this.model.viajes ?? [];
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
               checked: this.selecteds.filter(
                  (f) => f.viajeId == e.contrareciboViajeDetalleId
               ).length,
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
      return this.model.viajes.length > 0;
   }

   next() {
      this.model.viajes = [...this.selecteds];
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
         data.changedUnselectedRows.forEach((index) => {
            const item = self.grid.aureliaGrid.slickGrid.getDataItem(index);
            const itm = this.selecteds.filter(e => e.viajeId == item.contrareciboViajeDetalleId);
            if (itm.length) {
               const ndx = this.selecteds.indexOf(itm[0]);
               this.selecteds.splice(ndx, 1);
            }
         });
         data.changedSelectedRows.forEach(async (index) => {
            const item = self.grid.aureliaGrid.slickGrid.getDataItem(index);
            const travel: DatosCartaPorteViaje = {
               viajeId: item.contrareciboViajeDetalleId,
               viaje: `${item.folio} - ${item.socio} - ${item.descripcion}  `,
               camion: item.camion,
               camionId: item.camionId,
               socio: item.socio,
               socioId: item.socioId,
               cardinalidad: this.model.cardinalidad,
               tipoGeneracion: this.model.tipoGeneracion,
               autotransporte: new DatoCartaPorteAutotransporte(),
               figurasTransporte: [],
               mercancias: new DatoCartaPorteMercancia(),
            };

            travel.mercancias.cantidad = item.cantidad;
            travel.mercancias.pesoKG = item.cantidad * 1000;
            travel.referencia = item.referencia;

            const ndx = this.selecteds.filter(e => e.viajeId === travel.viajeId).length > 0;

            if (!ndx) {
               const page = await this.ds
                  .open({
                     viewModel: AddQuantityMerchaMulti,
                     model: travel,
                     lock: true,
                  })
                  .whenClosed();

               if (page.wasCancelled) {
                  this.notify.warning(
                     "Se ha cancelado el registro de las cantidades de mercancia"
                  );
                  return;
               }
               this.selecteds.push(travel);
            }

         });
      };
      this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(
         this.onSelectedRowsChanged
      );
   }
}
