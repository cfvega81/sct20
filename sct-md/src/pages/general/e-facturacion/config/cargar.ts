import { inject } from "aurelia-dependency-injection";
import { EventAggregator } from "aurelia-event-aggregator";
import { PageBase } from "components/page-base";
import { FeServices } from "services/fe-services";

@inject(EventAggregator, FeServices)
export class Cargar extends PageBase {
   model: any;
   fileCfdiCatGralesSelected: string;
   filePorteCatGralesSelected: string;
   fileCfdiProdGralesSelected: string;
   filePorteProdGralesSelected: string;

   versionesComprobante: string[] = ["3.3", "4.0"];
   versionComprobante: string;

   versionesCartaPorte: string[] = ["1.0", "2.0", "3.0", "3.1"];
   versionCartaPorte: string;

   constructor(ea: EventAggregator, private feServices: FeServices) {
      super(ea);
      this.clean();
   }

   async cargaCfdiCatGrales() {
      if (!this.versionComprobante) {
         this.notify("warning", "Debe seleccionar la versión del CFDI");
         return;
      }
      this.wait(
         true,
         "Cargando catálogos",
         "Espere mientras se hace la carga de catálogos."
      );
      const response = await this.feServices.cargarCatalogosGenerales(
         this.versionComprobante,
         this.model.files
      );
      this.clean();
      this.wait(false);
   }

   async cargaPorteCatGrales() {
      if (!this.versionCartaPorte) {
         this.notify(
            "warning",
            "Debe seleccionar la versión de la Carta Porte"
         );
         return;
      }
      this.wait(
         true,
         "Cargando catálogos",
         "Espere mientras se hace la carga de catálogos."
      );
      const response = await this.feServices.cargarCatalogosPorteGenerales(
         this.versionCartaPorte,
         this.model.files
      );
      this.clean();
      this.wait(false);
   }

   async cargaCfdiProdGrales() {
      if (!this.versionComprobante) {
         this.notify("warning", "Debe seleccionar la versión del CFDI");
         return;
      }
      this.wait(
         true,
         "Cargando catálogos",
         "Espere mientras se hace la carga de catálogos."
      );
      const response = await this.feServices.cargarCatalogosProductos(
         this.versionComprobante,
         this.model.files
      );
      this.clean();
      this.wait(false);
   }

   async cargaPorteProdGrales() {
      if (!this.versionCartaPorte) {
         this.notify(
            "warning",
            "Debe seleccionar la versión de la Carta Porte"
         );
         return;
      }
      this.wait(
         true,
         "Cargando catálogos",
         "Espere mientras se hace la carga de catálogos."
      );
      const response = await this.feServices.cargarCatalogosProductosPorte(
         this.versionCartaPorte,
         this.model.files
      );
      this.clean();
      this.wait(false);
   }

   clean() {
      this.fileCfdiCatGralesSelected = null;
      this.filePorteCatGralesSelected = null;
      this.fileCfdiProdGralesSelected = null;
      this.filePorteProdGralesSelected = null;
   }
}
