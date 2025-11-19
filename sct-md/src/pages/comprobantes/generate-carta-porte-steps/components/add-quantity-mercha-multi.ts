import { autoinject } from "aurelia-framework";
import { PageBase } from "../../../../components/page-base";
import { EventAggregator } from "aurelia-event-aggregator";
import { DialogController, DialogService } from "aurelia-dialog";
import { NotifyComponent } from "../../../../components/notify-component";
import { CurrencyHandler } from "../../../../components/html-events";
import {
   CartaPorteDefaults,
   DatoCartaPorteFiguraTransporte,
   DatosCartaPorteViaje,
   TipoGeneracionCartaPorte,
} from "../../../../models/comprobantes";
import { CamionServices } from "../../../../services/camion-services";
import { CfvRegex } from "../../../../components/cfv-regex";
import { TableEOptions } from "../../../../resources/elements/table-e";
import { AddTransportFigure } from "./add-transport-figure";
import Enumerable from "linq";
import { SettingsServices } from "../../../../services/settings-services";

@autoinject
export class AddQuantityMerchaMulti extends PageBase {
   title = "Cantidades de Mercancía";
   okLabel = "Aceptar";
   cancelLabel = "Cerrar";
   errors: any = {};
   cantidad: CurrencyHandler;
   vCantidad: number;
   pesoKG: CurrencyHandler;
   vPesoKG: number;
   model: DatosCartaPorteViaje;

   tipoPermiso: any;
   configuracionVehicular: any;
   vPesoBruto: number;
   pesoBruto: CurrencyHandler;

   items: Array<DatoCartaPorteFiguraTransporte> = [];
   options: TableEOptions;

   constructor(
      ea: EventAggregator,
      private readonly dc: DialogController,
      private readonly camionSvc: CamionServices,
      private readonly settingsSvc: SettingsServices,
      private readonly ds: DialogService,
      private readonly notifier: NotifyComponent
   ) {
      super(ea, true);
   }

   async activate(params) {
      const response = await this.settingsSvc.get('carta_porte_defaults');
      const cartaDef: CartaPorteDefaults = response.data.data.rootElement;

      this.model = params;
      this.vCantidad = this.model.mercancias.cantidad ?? 0;
      this.cantidad = new CurrencyHandler(
         this,
         (v, i) => {
            this.model.mercancias.cantidad = v;
            this.model.mercancias.pesoKG = v * 1000;
            this.vPesoKG = this.model.mercancias.pesoKG;
         },
         14,
         6,
         "0,0."
      );
      this.vPesoKG = this.model.mercancias.pesoKG ?? 0;
      this.pesoKG = new CurrencyHandler(
         this,
         (v, i) => {
            this.model.mercancias.pesoKG = v;
         },
         14,
         3,
         "0,0."
      );

      this.vPesoBruto = this.model.autotransporte.pesoBruto ?? 0;
      this.pesoBruto = new CurrencyHandler(
         this,
         (v, i) => {
            this.model.autotransporte.pesoBruto = v;
         },
         10,
         2,
         "0,0."
      );

      this.model.autotransporte.tipoPermiso = 
         this.model.autotransporte.tipoPermiso ?? cartaDef.tipoPermiso.name;
      this.model.autotransporte.tipoPermisoCode =
         this.model.autotransporte.tipoPermisoCode ?? cartaDef.tipoPermiso.code;
      this.tipoPermiso = this.tipoPermiso ?? { 
         code: this.model.autotransporte.tipoPermisoCode,
         name: this.model.autotransporte.tipoPermiso
      };

      this.model.autotransporte.numeroPermiso = 
         this.model.autotransporte.numeroPermiso ?? cartaDef.tipoPermiso.noPermiso;

      this.model.autotransporte.configuracionVehicular =
         this.model.autotransporte.configuracionVehicular ?? cartaDef.tipoCamion.name;
      this.model.autotransporte.configuracionVehicularCode =
         this.model.autotransporte.configuracionVehicularCode ?? cartaDef.tipoCamion.code;
      this.configuracionVehicular = this.configuracionVehicular ?? {
         code: this.model.autotransporte.configuracionVehicularCode,
         name: this.model.autotransporte.configuracionVehicular
      };

      this.model.autotransporte.aseguradora = 
         this.model.autotransporte.aseguradora ?? cartaDef.aseguradora.name;
      
      this.model.autotransporte.numeroPoliza = 
         this.model.autotransporte.numeroPoliza ?? cartaDef.aseguradora.poliza;

      const res = await this.camionSvc.get(this.model.camionId);
      if (res.status) {
         this.model.autotransporte.placas = res.data.placas;
         this.model.autotransporte.modelo = res.data.modelo;
      } else {
         this.notifier.warning(res.message);
      }
      await this.initTableE();
   }

   validate(): boolean {
      this.errors = {};
      let isValid = true;

      if (
         !this.model.mercancias.cantidad ||
         this.model.mercancias.cantidad <= 0
      ) {
         this.errors.cantidad = "Debe especificar la cantidad de la mercancía.";
         isValid = false;
      }
      if (!this.model.mercancias.pesoKG || this.model.mercancias.pesoKG <= 0) {
         this.errors.pesoKG = "Debe especificar la cantidad de peso en KG.";
         isValid = false;
      }

      if (this.model.tipoGeneracion == TipoGeneracionCartaPorte.SinViaje)
      {
         if(this.model.referencia == null ||this.model.referencia == undefined || this.model.referencia.trim().length == 0) {
            this.errors.referencia = "Debe especificar la referencia del viaje.";
            isValid = false;
         }
      }

      if (!this.tipoPermiso) {
         this.errors.tipoPermiso = "Debe seleccionar el tipo de permiso.";
         isValid = false;
      } else {
         this.model.autotransporte.tipoPermiso = this.tipoPermiso.name;
         this.model.autotransporte.tipoPermisoCode = this.tipoPermiso.code;
      }
      if (
         !this.model.autotransporte.numeroPermiso ||
         this.model.autotransporte.numeroPermiso == ""
      ) {
         this.errors.numeroPermiso = "Debe especificar el número de permiso.";
         isValid = false;
      }
      if (!this.configuracionVehicular) {
         this.errors.configuracionVehicular =
            "Debe seleccionar una configuración vehicular.";
         isValid = false;
      } else {
         this.model.autotransporte.configuracionVehicular =
            this.configuracionVehicular.name;
         this.model.autotransporte.configuracionVehicularCode =
            this.configuracionVehicular.code;
      }

      if (
         !CfvRegex.carta_porte_mercancia_autotransporte_anio_modelo.test(
            this.model.autotransporte.modelo
         )
      ) {
         this.errors.modelo =
            "Debe especificar el modelo del vehículo, año en 4 digitos a partir del 1900.";
         isValid = false;
      }

      if (
         isNaN(this.model.autotransporte.pesoBruto) ||
         this.model.autotransporte.pesoBruto <= 0
      ) {
         this.errors.pesoBruto = "Debe especificar el peso bruto del vehículo.";
         isValid = false;
      }

      if (
         !this.model.autotransporte.aseguradora ||
         this.model.autotransporte.aseguradora == ""
      ) {
         this.errors.aseguradora = "Debe especificar la compañia de seguros.";
         isValid = false;
      }
      if (
         !this.model.autotransporte.numeroPoliza ||
         this.model.autotransporte.numeroPoliza == ""
      ) {
         this.errors.numeroPoliza = "Debe especificar el n° de póliza.";
         isValid = false;
      }
      if (
         !this.model.autotransporte.placas ||
         this.model.autotransporte.placas == ""
      ) {
         this.errors.placas =
            "No se han especificado las placas, revise la información";
         isValid = false;
      }

      this.model.figurasTransporte = this.items;
      const q = Enumerable.from(this.items);
      if (!q.any()) {
         this.notifier.warning(
            "Debe seleccionar por lo menos una figura de autotransporte"
         );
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

   async initTableE() {
      this.options = {
         columns: [
            {
               header: "Tipo",
               size: "col-2",
               property: "tipo",
            },
            {
               header: "N° Licencia",
               size: "col-2",
               property: "numeroLicencia",
            },
            {
               header: "R.F.C.",
               size: "col-2",
               property: "rfc",
            },
            {
               header: "País",
               size: "col-2",
               property: "pais",
            },
            {
               header: "C.P.",
               size: "col-1",
               property: "codigoPostal",
            },
            {
               header: "Estado",
               size: "col-2",
               property: "estado",
            },
            {
               header: "",
               size: "col-1",
               property: "tipoCode",
               isAction: true,
               actions: [
                  {
                     action: async (i) => {
                        await this.edit(i);
                     },
                     class: "col-5 text-warning",
                     context: this,
                     icon: "fa-edit",
                     title: "Editar figura de transporte",
                  },
                  {
                     action: async (i) => {
                        const self = this;
                        this.notifier.confirm(
                           "Quitar figura de transporte",
                           "¿Deseas quitar la figura de transporte?",
                           () => {
                              self.items.splice(self.items.indexOf(i), 1);
                           },
                           () => {}
                        );
                     },
                     class: "offset-1 col-5 text-danger",
                     context: this,
                     icon: "fa-trash",
                     title: "Quitar figura de transporte",
                  },
               ],
            },
         ],
      };
   }

   async add(model: DatoCartaPorteFiguraTransporte) {
      model = model || new DatoCartaPorteFiguraTransporte();
      model.version = "3.1";
      const page = await this.ds
         .open({
            viewModel: AddTransportFigure,
            model: {
               model,
               id: this.model.socioId,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.notifier.warning(
            "Se ha cancelado el registro de la figura de transporte"
         );
         return;
      }
      await this.validateTransportFigure(page.output);
   }

   async edit(model: DatoCartaPorteFiguraTransporte) {
      if (!model) {
         this.notifier.warning(
            "No ha seleccionado figura de transporte a editar."
         );
         return;
      }
      const page = await this.ds
         .open({
            viewModel: AddTransportFigure,
            model: {
               model,
               id: this.model.socioId,
            },
            lock: true,
         })
         .whenClosed();
      if (page.wasCancelled) {
         this.notifier.warning(
            "Se ha cancelado el registro de la figura de transporte"
         );
         return;
      }
      await this.validateTransportFigure(page.output, true);
   }

   async validateTransportFigure(
      model: DatoCartaPorteFiguraTransporte,
      isEdit?: boolean
   ) {
      if (!isEdit) {
         this.items.push(model);
      }
   }
}
