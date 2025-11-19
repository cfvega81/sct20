/* eslint-disable @typescript-eslint/no-this-alias */
import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, observable } from "aurelia-framework";
import { Router } from "aurelia-router";
import { AureliaGridInstance, Formatters } from "aurelia-slickgrid";
import { BaseGrid } from "components/base-grid";
import { Calculadora, SaldoModel } from "components/calculadora";
import { CurrencyHandler } from "components/html-events";
import { PageBase } from "components/page-base";
import { ValidateModelBase } from "components/validate-model";
import Enumerable from "linq";
import { OperacionEnum, RegistrarContrareciboViaje } from "models/viajes";
import numeral from "numeral";
import { Confirmacion, ConfirmacionModel } from "pages/helpers/confirmacion";
import { FloatControlOptions } from "pages/helpers/float-control";
import { Socios } from "pages/search/socios";
import { ClienteServices } from "services/cliente-services";
import {
   PrintAction,
   PrintDocumentType,
   PrinterServices,
} from "services/printer-services";
import { ViajeServices } from "services/viaje-services";
import { Add, AddModel } from "./add";

@inject(
   EventAggregator,
   Router,
   ClienteServices,
   ViajeServices,
   DialogService,
   Calculadora,
   PrinterServices
)
export class Generate extends PageBase {
   title = "Registrar contrarecibo de viaje para ";
   descriptions = [];
   selected: any;
   modelo: RegistrarContrareciboViaje;
   clienteRazonSocial: string;
   socioRazonSocial: string;
   precioUnidad: CurrencyHandler;
   grid: GenerateGrid;
   @observable calcularRetencion: boolean;
   dicFuncs: { [key: string]: () => void } = {};

   calcularRetencionChanged(nv, ov) {
      this.modelo.saldo.calcularRetencion = nv;
      this.recalculateTotal();
   }

   constructor(
      ea: EventAggregator,
      private router: Router,
      private clienteSvc: ClienteServices,
      private viajeSvc: ViajeServices,
      private ds: DialogService,
      private calculadora: Calculadora,
      private printerSvc: PrinterServices
   ) {
      super(ea);
      const self = this;
      this.grid = new GenerateGrid([
         (e, args) => {
            self.modelo.detalle.splice(args.row, 1);
            self.grid.aureliaGrid.dataView.refresh();
            self.recalculateTotal();
         },
      ]);
      this.modelo = new RegistrarContrareciboViaje();
      this.modelo.saldo = new SaldoModel();
      this.calcularRetencion = true;
      this.modelo.detalle = [];
      this.precioUnidad = new CurrencyHandler(
         this,
         async (value) => {
            this.modelo.saldo.precioUnidad = value;
            await this.actualizarPrecio();
         },
         18,
         2,
         "$0,0."
      );
   }

   aureliaGridReady(aureliaGrid: AureliaGridInstance) {
      this.grid.aureliaGrid = aureliaGrid;
   }

   async actualizarPrecio() {
      for (const key in this.modelo.detalle) {
         if (Object.prototype.hasOwnProperty.call(this.modelo.detalle, key)) {
            const detalle = this.modelo.detalle[key];
            detalle.saldo.calcularRetencion =
               this.modelo.saldo.calcularRetencion;
            detalle.saldo.precioUnidad = this.modelo.saldo.precioUnidad;
            detalle.saldo = this.calculadora.calcularImpuestos(
               detalle.saldo,
               "viajes"
            );
         }
      }
      await this.recalculateTotal();
   }

   async buscarSocio() {
      const res = await this.ds
         .open({
            viewModel: Socios,
            model: { tieneCamiones: true },
            lock: false,
         })
         .whenClosed();
      if (res.wasCancelled) {
         return;
      }
      if (this.modelo.socioId != null && this.modelo.socioId != res.output.id) {
         const mod = new ConfirmacionModel();
         mod.message =
            "Al cambiar al socio se borraran los viajes capturados, ¿Desea continuar con el cambio de socio?";
         mod.title = "Confirmación de cambio de Socio";
         const resConf = await this.ds
            .open({ viewModel: Confirmacion, model: mod, lock: true })
            .whenClosed();
         if (resConf.wasCancelled) return;
         this.modelo.detalle.length = 0;
         this.grid.aureliaGrid.dataView.refresh();
      }
      this.modelo.socioId = res.output.socio.socioId;
      this.modelo.socioRFC = res.output.socio.rfc;
      this.socioRazonSocial = res.output.socio.razonSocial;
   }

   async activate(params, routeConfig, navigationInstruction) {
      const res = await this.clienteSvc.get(params.id);
      if (!res.status) {
         this.notify("alert", res.message);
         return;
      }
      this.modelo.clienteId = res.data.clienteId;
      this.modelo.clienteRFC = res.data.rfc;
      this.clienteRazonSocial = res.data.razonSocial;

      this.dicFuncs['c'] = this.onCalculate;
      this.dicFuncs['C'] = this.onCalculate;
      this.dicFuncs['a'] = this.onAdd;
      this.dicFuncs['A'] = this.onAdd;
      this.dicFuncs['b'] = this.onSearch;
      this.dicFuncs['B'] = this.onSearch;
      this.dicFuncs['r'] = this.onRegister;
      this.dicFuncs['R'] = this.onRegister;


      const body = document.querySelector("body");
      body.addEventListener('keydown', this.onKeyDown); 
   }

   onKeyDown = (ev: KeyboardEvent) => {
      if (ev.altKey) {
         const func = this.dicFuncs[ev.key];
         if (func) {
            func();
         }
      }
   };

   onAdd = () => {
      this.agregar();
   }

   onSearch = () => {
      this.buscarSocio();
   }

   onCalculate = () => {
      this.calcularRetencion = !this.calcularRetencion;
   }

   onRegister = () => {
      this.registrar();
   }

   onSelected(e, args) {
      this.selected = this.modelo.detalle[args.changedSelectedRows[0]];
   }

   attached(): void {
      super.attached();
      const options = new FloatControlOptions();
      options.canExecute = this.puedeRegistrar;
      options.isActive = true;
      options.ok = this.registrar;
      options.textOk = "Registrar";
      options.context = this;
      super.setActions(options);
   }

   deactivate(): void {
      const body = document.querySelector("body");
      body.removeEventListener('keydown', this.onKeyDown);
      super.deactivate();
      super.clearActions();
   }

   async agregar() {
      const errors = GenerateModelValidate.validate(this.modelo);

      if (errors.fail) {
         const self = this;
         GenerateModelValidate.showErrors(errors, (msg) => {
            self.notify("alert", msg);
         });
         return;
      }

      const mod = new AddModel();
      mod.calculadora = this.calculadora;
      mod.descriptions = this.descriptions;
      mod.socioId = this.modelo.socioId;
      mod.saldo = new SaldoModel();
      mod.saldo.precioUnidad = this.modelo.saldo.precioUnidad;
      mod.saldo.calcularRetencion = this.modelo.saldo.calcularRetencion;
      mod.referencias = this.modelo.detalle.map((e) => e.referencia);

      const win = await this.ds
         .open({ viewModel: Add, model: mod, lock: true })
         .whenClosed();
      if (win.wasCancelled) {
         return;
      }

      const existe = Enumerable.from(this.modelo.detalle)
         .where((e) => e.id === win.output.detalle.id)
         .any();

      if (existe) {
         this.notify(
            "warning",
            "Ya existe un viaje registrado con esa referencia."
         );
         return;
      }

      this.descriptions = win.output.descriptions;
      this.modelo.detalle.push(win.output.detalle);
      this.grid.aureliaGrid.dataView.refresh();

      await this.recalculateTotal();
   }

   async recalculateTotal() {
      const subTotal = Enumerable.from(this.modelo.detalle).sum(
         (e) => e.saldo.subTotal
      );
      const cantidad = Enumerable.from(this.modelo.detalle).sum(
         (e) => e.saldo.cantidad
      );

      const result = await this.viajeSvc.hacerOperacion(
         OperacionEnum.CalcularContrareciboViaje,
         {
            modelo: {
               subTotal: subTotal,
               calcularRetencion: this.modelo.saldo.calcularRetencion,
            },
         }
      );

      if (!result.status) {
         this.notify("warning", result.message);
         return;
      }

      this.modelo.saldo.cantidad = cantidad;
      this.modelo.saldo.subTotal = result.modelo.subTotal;
      this.modelo.saldo.impuestosRetenidos = result.modelo.impuestosRetenidos;
      this.modelo.saldo.impuestosTrasladados =
         result.modelo.impuestosTrasladados;
      this.modelo.saldo.total = result.modelo.total;
      this.modelo.saldo.retenciones = result.modelo.retenciones;
      this.modelo.saldo.traslados = result.modelo.traslados;
   }

   get subTotal(): string {
      return numeral(
         Enumerable.from(this.modelo.detalle).sum((e) => e.saldo.subTotal)
      ).format("$0,0.00");
   }

   puedeRegistrar(): boolean {
      return (
         this.modelo.clienteId > 0 &&
         this.modelo.socioId > 0 &&
         this.modelo.detalle.length > 0 &&
         this.modelo.saldo.precioUnidad > 0 &&
         this.modelo.descripcion &&
         this.modelo.descripcion.length > 0
      );
   }

   async registrar() {
      this.wait(
         true,
         "Registrando contrarecibo de viaje",
         "Espere mientras se registra el contrarecibo de viaje."
      );
      try {
         const res = await this.viajeSvc.registrarContrarecibo(this.modelo);
         if (!res.status) {
            this.notify("warning", res.message);
            return;
         }

         try {
            await this.printerSvc.generate({
               action: PrintAction.Print,
               items: [
                  {
                     documentType: PrintDocumentType.Contrarecibo,
                     documentId: [res.data.id],
                  },
               ],
            });
         } catch (error) {
            this.alert(`Impresión - ${error}`);
         }

         try {
            await this.printerSvc.generate({
               action: PrintAction.Download,
               items: [
                  {
                     documentType: PrintDocumentType.Contrarecibo,
                     documentId: [res.data.id],
                  },
               ],
            });
         } catch (error) {
            this.alert(`Descarga - ${error}`);
         }

         this.confirm({
            confirmLabel: "Generación de Contrarecibo de Viaje",
            message: `Se ha generado el contrarecibo de viaje con el folio ${res.data.folio}-${res.data.serie}`,
            onCancel: false,
            onOk: () => {
               this.router.navigateToRoute("viajes");
            },
         });
      } catch (ex) {
         this.notify("alert", ex);
      }
      this.wait(false);
   }
}

class GenerateModelValidate extends ValidateModelBase {
   static validate(model: RegistrarContrareciboViaje): any {
      const errors = { fail: false };
      this.validateProperty(
         model,
         "socioId",
         errors,
         "Debe seleccionar al socio",
         () => model.socioId != null
      );
      this.validateProperty(
         model,
         "descripcion",
         errors,
         "Debe especificar la descripción del viaje",
         () => true
      );
      this.validateProperty(
         model,
         "saldo.precioUnidad",
         errors,
         "Debe especificar la precio unitario del viaje",
         () => true
      );
      return errors;
   }
}

class GenerateGrid extends BaseGrid {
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
            id: "referencia",
            name: "Referencia",
            field: "referencia",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "camion",
            name: "Camión",
            field: "numeroCamion",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "placas",
            name: "Placas",
            field: "placasCamion",
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
         },
         {
            id: "cantidad",
            name: "Cantidad",
            field: "saldo.cantidad",
            formatter: Formatters.multiple,
            params: {
               formatters: [Formatters.complexObject, Formatters.decimal],
               minDecimal: 6,
               maxDecimal: 6,
            },
            sortable: true,
            minWidth: 100,
            maxWidth: 100,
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
            field: "saldo.subTotal",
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
            container: "#viaje-generate-slickgrid-container",
            bottomPadding: 150,
            applyResizeToContainer: true,
         },
         rowSelectionOptions: {
            selectActiveRow: true,
         },
         multiSelect: false,
      };
   }
}
