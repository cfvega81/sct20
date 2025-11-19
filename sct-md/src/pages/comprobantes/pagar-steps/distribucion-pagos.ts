import { DialogService } from "aurelia-dialog";
import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { BindingEngine, inject } from "aurelia-framework";
import { Router } from "aurelia-router";
import { Calculadora } from "components/calculadora";
import { FlowConstants, IStepFlow, MoveAction } from "components/flow";
import Enumerable from "linq";
import {
   PagarComprobanteModel,
   RegistrarDistribucionModel,
   RegistroPagoModel,
} from "models/comprobantes";
import { CapturarMonto } from "../components/capturar-monto";

@inject(EventAggregator, Router, BindingEngine, DialogService, Calculadora)
export class DistribucionPagos implements IStepFlow<PagarComprobanteModel> {
   title = "¿Como distribuirá los pagos?";
   name = "distribucion-pagos";
   errorMessage = "Debe distribuir el pago completo entre los comprobantes.";
   model: PagarComprobanteModel;
   subs: Subscription;
   subsOnBack: Subscription;
   comprobantes: any[];
   distribuciones: RegistrarDistribucionModel[];
   selectedPago: RegistroPagoModel;
   selectedComprobante: any;

   constructor(
      private readonly ea: EventAggregator,
      _router: Router,
      _bindingEngine: BindingEngine,
      private readonly ds: DialogService,
      private readonly calc: Calculadora
   ) {
      this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
      ea.publish(FlowConstants.REGISTER, {
         flow: this,
      });
   }

   detached() {
      this.subs.dispose();
   }

   validate(): boolean {
      const q = Enumerable.from(this.model.pagos).where((e) => e.pendiente > 0);
      if (q.any()) {
         return false;
      }

      this.model.distribuciones = this.distribuciones;
      return true;
   }

   init(model: PagarComprobanteModel) {
      this.model = model;
      this.comprobantes = this.model.resumen.comprobantes.map((c) => {
         this.initComprobante(c);
         return c;
      });
      this.distribuciones = [];
      if (this.model.distribuciones) {
         this.distribuciones = this.model.distribuciones;
      }
   }

   initComprobante(c: any) {
      c.aPagar = 0;
      c.saldo = c.porPagar;
   }

   selectPago(item: RegistroPagoModel) {
      this.model.pagos.map((e) => {
         e.selected = false;
         return e;
      });
      if (item) {
         item.selected = true;
      }
      this.selectedPago = item;
   }

   selectComprobante(item: any) {
      this.model.resumen.comprobantes.map((e) => {
         e.selected = false;
         return e;
      });
      if (item) {
         item.selected = true;
      }
      this.selectedComprobante = item;
   }

   selectDistribucion(item: RegistrarDistribucionModel) {
      this.distribuciones.map((e) => {
         e.selected = false;
         return e;
      });
      if (item) {
         item.selected = true;
      }
   }

   quitarDistribucion(index: number) {
      if (index > -1) {
         const item = this.distribuciones[index];
         item.cantidad = -item.cantidad;
         const comprobante = Enumerable.from(this.model.resumen.comprobantes)
            .where((e) => e.uuid == item.uuid)
            .first();
         const pago = Enumerable.from(this.model.pagos)
            .where((e) => e.referencia == item.referencia)
            .first();
         this.pagar(comprobante, pago, item);
         this.distribuciones.splice(index, 1);
      }
   }

   async distribuir() {
      if (!this.selectedPago) {
         this.ea.publish("notify", {
            type: "warning",
            message: "Debe seleccionar un pago.",
         });
         return;
      }
      if (!this.selectedComprobante) {
         this.ea.publish("notify", {
            type: "warning",
            message: "Debe seleccionar un comprobante.",
         });
         return;
      }

      if (this.selectedPago.pendiente === 0) {
         this.ea.publish("notify", {
            type: "warning",
            message: "Este pago ya esta distribuido por completo.",
         });
         return;
      }

      if (this.selectedComprobante.saldo === 0) {
         this.ea.publish("notify", {
            type: "warning",
            message: "Este comprobante ya no tiene adeudo que saldar.",
         });
         return;
      }

      const res = await this.ds
         .open({
            viewModel: CapturarMonto,
            model: {
               pago: this.selectedPago,
               comprobante: this.selectedComprobante,
            },
         })
         .whenClosed();

      if (!res.wasCancelled) {
         this.pagar(this.selectedComprobante, this.selectedPago, res.output);
         this.distribuciones.push(res.output);
      }

      this.selectComprobante(null);
      this.selectPago(null);
   }

   distribuirLineal() {
      this.limpiarDistribuciones();
      this.model.pagos.forEach((pago) => {
         if (pago.pendiente > 0) {
            this.model.resumen.comprobantes.forEach((comprobante) => {
               if (comprobante.saldo > 0 && pago.pendiente > 0) {
                  const distribucion = new RegistrarDistribucionModel();
                  distribucion.folio = comprobante.folio;
                  distribucion.uuid = comprobante.uuid;
                  distribucion.referencia = pago.referencia;
                  distribucion.formaDePago = pago.formaDePago.code;
                  distribucion.cantidad =
                     comprobante.saldo > pago.pendiente
                        ? pago.pendiente
                        : comprobante.saldo;
                  distribucion.porcentaje =
                     distribucion.cantidad / pago.cantidad;
                  distribucion.fechaPago = pago.fechaPago;
                  this.pagar(comprobante, pago, distribucion);
                  this.distribuciones.push(distribucion);
               }
            });
         }
      });
   }

   limpiarDistribuciones() {
      this.model.pagos.map((p) => {
         p.pendiente = p.cantidad;
      });
      this.model.resumen.comprobantes.map((c) => {
         this.initComprobante(c);
      });
      this.distribuciones.length = 0;
      this.distribuciones = [];
   }

   pagar(
      comprobante: any,
      pago: RegistroPagoModel,
      distribucion: RegistrarDistribucionModel
   ) {
      pago.pendiente = this.calc.restar(pago.pendiente, distribucion.cantidad);
      comprobante.aPagar = this.calc.sumar(
         comprobante.aPagar,
         distribucion.cantidad
      );
      comprobante.saldo = this.calc.restar(
         comprobante.porPagar,
         comprobante.aPagar
      );
   }

   next() {
      const rq = new MoveAction<PagarComprobanteModel>();
      rq.from = this.name;
      rq.model = this.model;
      rq.to = "validar";
      this.ea.publish(FlowConstants.MOVE2, rq);
   }
}
