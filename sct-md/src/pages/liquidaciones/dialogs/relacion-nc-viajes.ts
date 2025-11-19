import { DialogController } from "aurelia-dialog";
import { autoinject, observable } from "aurelia-framework";
import { NotifyComponent } from "components/notify-component";
import numeral from "numeral";
import {
   SelectionMode,
   TableECurrencyFormat,
   TableEOptions,
} from "resources/elements/table-e";
import { LiquidacionesServices } from "services/liquidaciones-services";
import { ViajeServices } from "services/viaje-services";

@autoinject()
export class RelacionNCViajes {
   cancelLabel = "Cerrar";
   okLabel = "Guardar";
   options: TableEOptions;
   viajes = [];
   @observable nc = null;

   ncChanged(nv) {
      this.viajes = [];
   }

   constructor(
      private readonly dc: DialogController,
      private readonly viajesSvc: ViajeServices,
      private readonly liquidacionesSvc: LiquidacionesServices,
      private readonly notify: NotifyComponent
   ) {}

   async activate(params, routeConfig, navigationInstruction) {
      this.initTableE();
   }

   initTableE() {
      this.options = {
         selectionMode: SelectionMode.Muchos_Renglones,
         columns: [
            {
               header: "Folio CV",
               size: "col-1",
               property: "folio",
            },
            {
               header: "Socio",
               size: "col-2 text-nowrap overflow-hidden",
               shake: true,
               property: "razonSocial",
            },
            {
               header: "Descripción",
               size: "col-3 text-nowrap overflow-hidden",
               shake: true,
               property: "detalle",
            },
            {
               header: "Referencia",
               size: "col-1_5 text-nowrap overflow-hidden",
               property: "referencia",
            },
            {
               header: "Sub-Total",
               size: "col-1_5 text-right",
               property: "importe",
               render: TableECurrencyFormat,
            },
            {
               header: "Total",
               size: "col-1_5 text-right",
               property: "total",
               render: TableECurrencyFormat,
            },
            {
               header: "Importe",
               size: "col-1_5 text-right",
               property: "montoNC",
               canEdit: true,
               onChange: () => this.refreshAmmount(),
               render: TableECurrencyFormat,
            },
         ],
      };
   }

   selectedRow = () => this.refreshAmmount();

   refreshAmmount = () => {
      const seleccionados = this.viajes.filter(this.predicateSelected);         
      if (seleccionados.length)          {
         const asignado = seleccionados.map((e) => e.montoNC).reduce((t, a) => numeral(t).add(a));
         this.nc.asignado = asignado;
      } else {
         this.nc.asignado = 0;
      }
   };

   async getTravels() {
      const data = await this.viajesSvc.obtenerPorNC(this.nc.notaCreditoId);
      if (data.status) {
         this.viajes = data.data;
         this.notify.info(data.message);
         return;
      }
      this.notify.error(data.message);
   }

   async clearTravels() {
      const data = await this.viajesSvc.limpiarPorNC(this.nc.notaCreditoId);
      if (data.status) {
         this.viajes = data.data;
         this.notify.info(data.message);
         this.dc.close(true);
         return;
      }
      this.notify.error(data.message);
   }

   predicateSelected = (e) => e.selected && e.montoNC > 0;

   get canSave(): boolean {
      if (!this.viajes) {
         return false;
      }
      const result =
         this.viajes.filter(this.predicateSelected).length > 0;
      return result;
   }

   async ok() {
      const seleccionados = this.viajes
      .filter(this.predicateSelected);
      let acumulado = numeral(0);
      seleccionados
         .map((e) => acumulado = acumulado.add(e.montoNC))
      const asignado = acumulado.value();
      const xpendiente = numeral(this.nc.pendiente);
      const lpendiente = xpendiente.format('($0,0.00)');
      const npendiente = numeral(lpendiente).value();

      if (asignado > npendiente) {
         this.notify.warning(
            `Ha excedido el monto pendiente (${lpendiente}) de la nota de crédito en la distribución.`
         );
         return;
      }

      if (npendiente !== asignado) {
         this.notify.warning(
            `Debe asignar todo el monto pendiente (${lpendiente}) de la nota de crédito a los viajes.`
         );
         return;
      }

      const response = await this.liquidacionesSvc.registrarRelacionNC(
         this.nc.notaCreditoId,
         seleccionados
      );
      if (response.status) {
         this.notify.success(response.message);
         this.dc.ok(true);
         return;
      }
      this.notify.error(response.message);
   }
}
