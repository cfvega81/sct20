import { DialogController, DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { CurrencyHandler } from "components/html-events";
import { NotifyComponent } from "components/notify-component";
import { PageBase } from "components/page-base";
import Enumerable from "linq";
import {
   DatoCartaPorteMercancia,
   DatoCartaPorteMercanciaTransportada,
   TipoCardinalidadCartaPorte,
} from "models/comprobantes";
import { TableEOptions } from "resources/elements/table-e";
import { FeServices } from "services/fe-services";
import { AddMerchandiseTransport } from "./add-merchandise-transport";
PLATFORM.moduleName("./add-merchandise-transport");

@inject(
   EventAggregator,
   DialogController,
   FeServices,
   DialogService,
   NotifyComponent
)
export class AddMerchandise extends PageBase {
   title = "Agregar mercancia";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   model: DatoCartaPorteMercancia;
   errors: any = {};
   producto: any;
   unidad: any;
   cantidad: CurrencyHandler;
   vCantidad: number;
   pesoKG: CurrencyHandler;
   vPesoKG: number;
   options: TableEOptions;

   constructor(
      ea: EventAggregator,
      private dc: DialogController,
      private feSvc: FeServices,
      private ds: DialogService,
      private notifier: NotifyComponent
   ) {
      super(ea, true);
   }

   activate(params, routeConfig, navigationInstruction) {
      this.model = params;
      this.model.transportadas = this.model.transportadas ?? [];
      this.vCantidad = this.model.cantidad ?? 0;
      this.cantidad = new CurrencyHandler(
         this,
         (v, i) => {
            this.model.cantidad = v;
            this.model.pesoKG = v * 1000;
            this.vPesoKG = this.model.pesoKG;
         },
         11,
         6,
         "0,0."
      );
      this.vPesoKG = this.model.pesoKG ?? 0;
      this.pesoKG = new CurrencyHandler(
         this,
         (v, i) => {
            this.model.pesoKG = v;
         },
         14,
         3,
         "0,0."
      );
      this.initTableE();
   }

   initTableE() {
      this.options = {
         columns: [
            {
               header: "Cantidad",
               size: "col-3",
               property: "cantidad",
            },
            {
               header: "Origen",
               size: "col-4",
               property: "origen",
            },
            {
               header: "Destino",
               size: "col-4",
               property: "destino",
            },
            {
               header: "",
               size: "col-1",
               property: "cantidad",
               isAction: true,
               actions: [
                  {
                     action: async (i) => {
                        await this.edit(i);
                     },
                     class: "col-5 text-warning",
                     context: this,
                     icon: "fa-edit",
                     title: "Editar translado",
                  },
                  {
                     action: async (i) => {
                        const self = this;
                        this.notifier.confirm(
                           "Quitar translado",
                           "¿Deseas quitar el translado?",
                           () => {
                              self.model.transportadas.splice(
                                 self.model.transportadas.indexOf(i),
                                 1
                              );
                           },
                           () => {}
                        );
                     },
                     class: "offset-1 col-5 text-danger",
                     context: this,
                     icon: "fa-trash",
                     title: "Quitar translado",
                  },
               ],
            },
         ],
      };
   }

   validate() {
      this.errors = {};
      let isValid = true;
      const q = Enumerable.from(this.model.transportadas);
      if (!this.model.descripcion || this.model.descripcion.length == 0) {
         this.errors.descripcion =
            "Debe especificar la descripción de la mercancia";
         isValid = false;
      }
      if (this.model.cardinalidad == TipoCardinalidadCartaPorte.Simple) {
         if (!this.model.cantidad || this.model.cantidad <= 0) {
            this.errors.cantidad =
               "Debe especificar la cantidad de la mercancía.";
            isValid = false;
         }
         if (!this.model.pesoKG || this.model.pesoKG <= 0) {
            this.errors.pesoKG = "Debe especificar la cantidad de peso en KG.";
            isValid = false;
         }
      }

      if (!this.producto) {
         this.errors.producto = "Debe seleccionar el producto.";
         isValid = false;
      } else {
         this.model.producto = this.producto.name;
         this.model.productoCode = this.producto.code;
      }
      if (!this.unidad) {
         this.errors.unidad =
            "Debe seleccionar la unidad de peso de la mercancia.";
         isValid = false;
      } else {
         this.model.unidad = this.unidad.name;
         this.model.unidadCode = this.unidad.code;
      }
      if (!q.any()) {
         this.errors.transportadas =
            "Debe registrar por lo menos un transporte";
         isValid = false;
      }

      return isValid;
   }

   ok() {
      if (!this.validate()) {
         this.warning("Uno o mas campos no cumplen con las validaciones");
         return;
      }
      this.dc.ok(this.model);
   }

   async add(model: DatoCartaPorteMercanciaTransportada) {
      model = model || new DatoCartaPorteMercanciaTransportada();
      const page = await this.ds
         .open({
            viewModel: AddMerchandiseTransport,
            model: {
               model,
               origenes: this.model.origenes,
               destinos: this.model.destinos,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.warning("Se ha cancelado el registro del traslado de mercancia");
         return;
      }
      await this.validateTransport(page.output);
   }

   async edit(model: DatoCartaPorteMercanciaTransportada) {
      if (!model) {
         this.warning("No ha seleccionado ubicación a editar.");
         return;
      }
      const page = await this.ds
         .open({
            viewModel: AddMerchandiseTransport,
            model: {
               model,
               origenes: this.model.origenes,
               destinos: this.model.destinos,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.warning("Se ha cancelado el registro de la ubicación");
         return;
      }
      await this.validateTransport(page.output, true);
   }

   async validateTransport(
      model: DatoCartaPorteMercanciaTransportada,
      isEdit?: boolean
   ) {
      if (!isEdit) {
         this.model.transportadas.push(model);
      }
   }
}
