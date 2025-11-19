import { autoinject } from "aurelia-framework";
import { NotifyComponent } from "../components/notify-component";
import { ConfiguracionComprobante } from "../models/comprobantes";
import { Contable } from "../models/settings";
import { FeServices } from "../services/fe-services";
import { SettingsServices } from "../services/settings-services";

@autoinject
export class ViajeConfigServices {
   contable: Contable;
   viaje: ConfiguracionComprobante;
   private isValid = false;

   constructor(
      private readonly settings: SettingsServices,
      private readonly fe: FeServices,
      private readonly notify: NotifyComponent
   ) {}

   async init() {
      await this.getContable();
      await this.getViaje();
   }

   private getContable = async () => {
      const response = await this.settings.get("contable");
      if (!response.status) {
         this.notify.error(
            "No se pudo recuperar la configuración contable (ViajeConfigService)"
         );
         return;
      }
      this.isValid = true;
      this.contable = response.data.data.rootElement;
   };

   private getViaje = async () => {
      if (!this.isValid) {
         return;
      }
      const version = this.contable.versionComprobante.replace(".", "_");
      const response = await this.fe.obtenerConfigComprobante(
         `viaje_${version}`
      );
      if (!response.status) {
         this.notify.error(
            "No se pudo recuperar la configuracionde viajes (ViajeConfigService)"
         );
         return;
      }
      this.viaje = response.data;
   };

   calcular(data: {
      importe: number;
      calcularImpuestos: boolean;
      excluirRetencion: boolean;
   }): {
      importe: number;
      traslados: number;
      retenciones: number;
      total: number;
   } {
      let traslados = 0;
      let retenciones = 0;
      const { importe, calcularImpuestos, excluirRetencion } = data;
      if (calcularImpuestos) {
         traslados = this.viaje.traslados
            .map((e) => importe * e.tasaOCuota)
            .reduce((tot, act) => tot + act);
         if (!excluirRetencion) {
            retenciones = this.viaje.retenciones
               .map((e) => importe * e.tasaOCuota)
               .reduce((tot, act) => tot + act);
         }
      }
      const total = importe + traslados - retenciones;
      return {
         importe,
         traslados,
         retenciones,
         total,
      };
   }
}
