import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { ElementEvents, inject, observable, PLATFORM } from "aurelia-framework";
import { Router } from 'aurelia-router';
import { PageBase } from "components/page-base";
import { AureliaGridInstance, Column, Formatters, SlickGrid } from 'aurelia-slickgrid';
import { Add, AddModel } from "./add";
import { Socios } from "pages/search/socios";
import Enumerable from "linq";
import numeral, { _ } from 'numeral';
import { Confirmacion, ConfirmacionModel } from "pages/helpers/confirmacion";
import { FloatControlOptions } from "pages/helpers/float-control";
import { CurrencyHandler } from "components/html-events";
import { ViajeServices } from "services/viaje-services";
import { EditarContrareciboViaje, EditModel, OperacionEnum, ViajeReferencia } from "models/viajes";
import { Calculadora, SaldoModel } from "components/calculadora";
import { ValidateModelBase } from "components/validate-model";
import { BaseGrid } from "components/base-grid";
import { PrintAction, PrintDocumentType, PrinterServices } from "services/printer-services";
import { Edit } from "./edit";
PLATFORM.moduleName("./edit");

@inject(EventAggregator, Router, ViajeServices, DialogService, Calculadora, PrinterServices)
export class Update extends PageBase {
    title: string;
    descriptions = [];
    selected: any;
    modelo: EditarContrareciboViaje;
    clienteRazonSocial: string;
    socioRazonSocial: string;
    precioUnidad: CurrencyHandler;
    grid: UpdateGrid;
    numViajes: number;
    @observable calcularRetencion: boolean;

    calcularRetencionChanged(nv, ov) {
        this.modelo.saldo.calcularRetencion = nv;
        this.modelo.detalle?.map(e => {
            e.saldo.calcularRetencion = nv;
        });
        this.recalculateTotal();
    }

    constructor(
        ea: EventAggregator,
        private router: Router,
        private viajeSvc: ViajeServices,
        private ds: DialogService,
        private calculadora: Calculadora,
        private printerSvc: PrinterServices
    ) {
        super(ea);
        var self = this;

        var onDelete = (e, args) => {
            const detalle = self.modelo.detalle[args.row];
            if (!detalle.puedeEditar) {
                self.warning('No se puede modificar este viaje por que esta facturado');
                return;
            }
            self.modelo.detalle.splice(args.row, 1);
            self.grid.aureliaGrid.dataView.refresh();
            self.recalculateTotal();
        };

        var onEdit = async (e, args) => {
            const model: EditModel = new EditModel();
            model.detalle = self.modelo.detalle[args.row];

            if (!model.detalle.puedeEditar) {
                self.warning('No se puede modificar este viaje por que esta facturado');
                return;
            }

            model.calculadora = self.calculadora;
            model.descriptions = self.descriptions;
            model.socioId = self.modelo.socioId;
            model.saldo = new SaldoModel();
            model.saldo.cantidad = model.detalle.saldo.cantidad;
            model.saldo.precioUnidad = model.detalle.saldo.precioUnidad;
            model.saldo.calcularRetencion = model.detalle.saldo.calcularRetencion;
            model.referencias = self.modelo.detalle.map((e) => {
                return {
                    id: e.contrareciboDetalleId,
                    referencia: e.referencia
                };
            });

            var page = await self.ds.open({ viewModel: Edit, model, lock: true }).whenClosed();
            if (!page.wasCancelled) {
                self.descriptions = page.output.descriptions;
                //self.modelo.detalle.splice(args.row, 1);
                self.grid.aureliaGrid.dataView.refresh();
                setTimeout(async () => {
                    page.output.detalle.estaSucio = true;
                    //this.modelo.detalle.push(page.output.detalle);
                    self.grid.aureliaGrid.gridService.renderGrid();
                    await self.recalculateTotal();
                }, 0);
            }
        };

        this.grid = new UpdateGrid([onEdit, onDelete]);
        this.modelo = new EditarContrareciboViaje();
        this.modelo.saldo = new SaldoModel();
        this.calcularRetencion = true;
        this.modelo.detalle = [];
        this.precioUnidad = new CurrencyHandler(this, async value => {
            this.modelo.saldo.precioUnidad = value;
            await this.actualizarPrecio();
        }, 18, 2, '$0,0.');
    }

    aureliaGridReady(aureliaGrid: AureliaGridInstance) {
        this.grid.aureliaGrid = aureliaGrid;
    }

    async actualizarPrecio() {
        for (const key in this.modelo.detalle) {
            if (Object.prototype.hasOwnProperty.call(this.modelo.detalle, key)) {
                const detalle = this.modelo.detalle[key];
                detalle.saldo.calcularRetencion = this.modelo.saldo.calcularRetencion;
                detalle.saldo.precioUnidad = this.modelo.saldo.precioUnidad;
                detalle.saldo = this.calculadora.calcularImpuestos(detalle.saldo, 'viajes');
            }
        }
        await this.recalculateTotal();
        this.grid.aureliaGrid.gridService.renderGrid();
    }

    async buscarSocio() {
        const res = await this.ds.open({ viewModel: Socios, model: { tieneCamiones: true }, lock: false }).whenClosed();
        if (res.wasCancelled) {
            return;
        }
        if (this.modelo.socioId != null && this.modelo.socioId != res.output.id) {
            const mod = new ConfirmacionModel();
            mod.message = "Al cambiar al socio se borraran los viajes capturados, ¿Desea continuar con el cambio de socio?";
            mod.title = "Confirmación de cambio de Socio";
            const resConf = await this.ds.open({ viewModel: Confirmacion, model: mod, lock: true }).whenClosed();
            if (resConf.wasCancelled) return;
            this.modelo.detalle.length = 0;
            this.grid.aureliaGrid.dataView.refresh();
        }
        this.modelo.socioId = res.output.socio.socioId;
        this.modelo.socioRFC = res.output.socio.rfc;
        this.socioRazonSocial = res.output.socio.razonSocial;
    }

    async activate(params, routeConfig, navigationInstruction) {
        const res = await this.viajeSvc.obtenerContrarecibo(params.id, {
            traerHijosInactivos: false
        });
        if (!res.status) {
            this.notify('alert', res.message);
            return;
        }
        this.socioRazonSocial = res.data.socio.razonSocial;
        this.modelo.contrareciboId = res.data.contrareciboViajeId;
        this.modelo.socioId = res.data.socio.socioId;
        this.modelo.socioRFC = res.data.socio.rfc;
        this.modelo.descripcion = res.data.descripcion;
        this.modelo.saldo.cantidad = res.data.cantidad;
        this.modelo.saldo.precioUnidad = res.data.precioUnidad;
        this.modelo.saldo.impuestosRetenidos = res.data.impuestosRetenidos;
        this.modelo.saldo.impuestosTrasladados = res.data.impuestosTrasladados;
        this.modelo.saldo.subTotal = res.data.subTotal;
        this.modelo.saldo.total = res.data.total;
        this.modelo.serie = res.data.serie;
        this.modelo.folio = res.data.folio;
        res.data.detalle.forEach(det => {
            if (!det.estatus) return;
            const d = {
                camionId: det.camionId,
                contrareciboDetalleId: det.contrareciboViajeDetalleId,
                descripcion: det.descripcion,
                id: det.referencia,
                referencia: det.referencia,
                numeroCamion: det.camion.numero,
                numeroPermiso: det.permiso.numero,
                permisoId: det.permisoId,
                placasCamion: det.camion.placas,
                estatus: det.estatus,
                puedeEditar: !Enumerable.from(det.comprobantes).where((e: any) => e.comprobante.estatus === 1).any(),
                estaSucio: false,
                saldo: new SaldoModel()
            }
            d.saldo.cantidad = det.cantidad;
            d.saldo.precioUnidad = det.precioUnidad;
            d.saldo.subTotal = det.subTotal;
            d.saldo.calcularRetencion = this.calcularRetencion;
            this.modelo.detalle.push(d);
        });
        this.numViajes = this.modelo.detalle.length;
        this.calcularRetencion = res.data.impuestosRetenidos > 0;
        this.modelo.clienteId = res.data.cliente.clienteId;
        this.modelo.clienteRFC = res.data.cliente.rfc;
        this.clienteRazonSocial = res.data.cliente.razonSocial;
        this.title = `Actualizar contrarecibo de viaje ${this.modelo.folio}-${this.modelo.serie}`;
    }

    onSelected(e, args) {
        this.selected = this.modelo.detalle[args.changedSelectedRows[0]];
    }

    attached(): void {
        super.attached();
        const options = new FloatControlOptions();
        options.canExecute = this.puedeEditar;
        options.isActive = true;
        options.ok = this.editar;
        options.textOk = "Actualizar";
        options.context = this;
        super.setActions(options);
    }

    deactivate(): void {
        super.deactivate();
        super.clearActions();
    }

    async agregar() {
        var errors = GenerateModelValidate.validate(this.modelo);

        if (errors.fail) {
            var self = this;
            GenerateModelValidate.showErrors(errors, (msg) => { self.notify('alert', msg) });
            return;
        }

        const mod = new AddModel();
        mod.calculadora = this.calculadora;
        mod.descriptions = this.descriptions;
        mod.socioId = this.modelo.socioId;
        mod.saldo = new SaldoModel();
        mod.saldo.precioUnidad = this.modelo.saldo.precioUnidad;
        mod.saldo.calcularRetencion = this.modelo.saldo.calcularRetencion;
        mod.referencias = this.modelo.detalle.map(e => e.referencia);

        const win = await this.ds.open({ viewModel: Add, model: mod, lock: true }).whenClosed();
        if (win.wasCancelled) {
            return;
        }

        win.output.detalle.puedeEditar = true;
        win.output.detalle.estaSucio = true;

        const existe = Enumerable.from(this.modelo.detalle).where(e =>
            e.id === win.output.detalle.id
        ).any();

        if (existe) {
            this.notify('warning', 'Ya existe un viaje registrado con esa referencia.');
            return;
        }

        this.descriptions = win.output.descriptions;
        this.modelo.detalle.push(win.output.detalle);
        this.grid.aureliaGrid.dataView.refresh();

        await this.recalculateTotal();
    }

    async recalculateTotal() {
        const subTotal = Enumerable.from(this.modelo.detalle).sum(e => e.saldo.subTotal);
        const cantidad = Enumerable.from(this.modelo.detalle).sum(e => e.saldo.cantidad);

        const result = await this.viajeSvc.hacerOperacion(OperacionEnum.CalcularContrareciboViaje, {
            modelo: {
                subTotal: subTotal,
                calcularRetencion: this.modelo.saldo.calcularRetencion
            }
        });

        if (!result.status) {
            this.notify('warning', result.message);
            return;
        }

        this.modelo.saldo.cantidad = cantidad;
        this.modelo.saldo.subTotal = result.modelo.subTotal;
        this.modelo.saldo.impuestosRetenidos = result.modelo.impuestosRetenidos;
        this.modelo.saldo.impuestosTrasladados = result.modelo.impuestosTrasladados;
        this.modelo.saldo.total = result.modelo.total
        this.modelo.saldo.retenciones = result.modelo.retenciones;
        this.modelo.saldo.traslados = result.modelo.traslados;
    }

    get subTotal(): string {
        return numeral(Enumerable.from(this.modelo.detalle).sum(e => e.saldo.subTotal)).format("$0,0.00");
    }

    puedeEditar(): boolean {
        return this.modelo.contrareciboId > 0 && this.modelo.clienteId > 0 && this.modelo.socioId > 0
            && this.modelo.detalle.length > 0 && this.modelo.saldo.precioUnidad > 0 && this.modelo.descripcion
            && this.modelo.descripcion.length > 0;
    }

    async editar() {
        this.wait(true, 'Editando contrarecibo de viaje', 'Espere mientras se actualiza la información el contrarecibo de viaje.');
        try {
            const res = await this.viajeSvc.editarContrarecibo(this.modelo);
            if (!res.status) {
                this.notify('warning', res.message);
                return;
            }

            await this.printerSvc.generate({
                action: PrintAction.Download,
                items: [
                    {
                        documentType: PrintDocumentType.Contrarecibo,
                        documentId: [res.data.id]
                    }
                ]
            })

            this.confirm({
                confirmLabel: 'Actualización de Contrarecibo de Viaje',
                message: `Se ha actualizado el contrarecibo de viaje con el folio ${res.data.folio}-${res.data.serie}`,
                onCancel: false,
                onOk: () => { this.router.navigateToRoute('viajes'); }
            });
        }
        catch (ex) {
            this.notify('alert', ex);
        }
        finally {
            this.wait(false);
        }
    }
}

class GenerateModelValidate extends ValidateModelBase {
    static validate(model: EditarContrareciboViaje): any {
        let errors: any = { fail: false };
        this.validateProperty(model, 'socioId', errors, 'Debe seleccionar al socio', () => model.socioId != null);
        this.validateProperty(model, 'descripcion', errors, 'Debe especificar la descripción del viaje', () => true);
        this.validateProperty(model, 'saldo.precioUnidad', errors, 'Debe especificar la precio unitario del viaje', () => true);
        return errors;
    }
}

class UpdateGrid extends BaseGrid {
    initialize() {
        const onEdit: Function = this.args[0];
        const onDelete: Function = this.args[1];

        var disabledIfBilling = (stringElement, canEdit): string => {
            const element = document.createElement("i");
            element.className = stringElement.replace('<i class="', "").replace('"></i>', "");
            if (!canEdit) {
                element.classList.add("text-disabled");
                element.title = "No tiene permitido usar esta función";
            }
            return element.outerHTML;
        };

        this.columnDefinitions = [
            {
                id: 'edit', field: 'id', excludeFromColumnPicker: true, excludeFromGridMenu: true, excludeFromHeaderMenu: true,
                formatter: (row: number, cell: number, value: any, columnDef: Column<any>, dataContext: any, grid: SlickGrid) => {
                    return disabledIfBilling(Formatters.editIcon(row, cell, value, columnDef, dataContext, grid), dataContext.puedeEditar);
                },
                minWidth: 30, maxWidth: 30,
                onCellClick: (_e: Event, args: any) => { onEdit(_e, args); }
            },
            {
                id: 'delete', field: 'id', excludeFromColumnPicker: true, excludeFromGridMenu: true, excludeFromHeaderMenu: true,
                formatter: (row: number, cell: number, value: any, columnDef: Column<any>, dataContext: any, grid: SlickGrid) => {
                    return disabledIfBilling(Formatters.deleteIcon(row, cell, value, columnDef, dataContext, grid), dataContext.puedeEditar);
                },
                minWidth: 30, maxWidth: 30,
                onCellClick: (_e: Event, args: any) => { onDelete(_e, args); }
            },
            { id: 'referencia', name: 'Referencia', field: 'referencia', sortable: true, minWidth: 100, maxWidth: 200 },
            { id: 'camion', name: 'Camión', field: 'numeroCamion', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'placas', name: 'Placas', field: 'placasCamion', sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'cantidad', name: 'Cantidad', field: 'saldo.cantidad', formatter: Formatters.multiple, params: { formatters: [Formatters.complexObject, Formatters.decimal], minDecimal: 6, maxDecimal: 6 }, sortable: true, minWidth: 100, maxWidth: 100 },
            { id: 'descripcion', cssClass: 'enable-shake', name: 'Descripción', field: 'descripcion', sortable: true, minWidth: 100 },
            { id: 'importe', name: 'Importe', field: 'saldo.subTotal', formatter: Formatters.multiple, params: { formatters: [Formatters.complexObject, Formatters.dollar] }, sortable: true, minWidth: 100, maxWidth: 100 },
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
                selectActiveRow: true
            },
            multiSelect: false
        };
    }
}