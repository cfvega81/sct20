import { EventAggregator, Subscription } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { AureliaGridInstance, OnSelectedRowsChangedEventArgs, SlickEventData } from "aurelia-slickgrid";
import { SaldoModel } from "components/calculadora";
import { FlowConstants, IStepFlow, MoveAction, RegisterAction } from "components/flow";
import Enumerable from "linq";
import { GenerarComprobanteModel } from "models/comprobantes";
import { ConsultarViajeTipo, ContrarecibosGrid } from "models/viajes";
import { ViajeServices } from "services/viaje-services";

@inject(EventAggregator, ViajeServices)
export class SeleccionContrarecibosViaje implements IStepFlow<GenerarComprobanteModel> {
    name: string = "seleccionContrarecibosViaje";
    errorMessage: string = "No ha seleccionado los viajes a facturar.";
    model: GenerarComprobanteModel;
    subs: Subscription;
    grid: ContrarecibosGrid;
    items: any[] = [];
    saldo: SaldoModel;
    saldoSel: SaldoModel;
    onSelectedRowsChanged: (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => void;

    constructor(private ea: EventAggregator, private viajeSvc: ViajeServices) {
        this.subs = ea.subscribe(`${FlowConstants.STEP}:${this.name}`, this.init);
        var rq = new RegisterAction<GenerarComprobanteModel>();
        rq.flow = this;
        ea.publish(FlowConstants.REGISTER, rq);
        this.grid = new ContrarecibosGrid();
    }

    detached() {
        this.subs.dispose();
        this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.unsubscribe(this.onSelectedRowsChanged);
    }

    validate(): boolean {
        return this.model.idsParaTimbrar.length > 0;
    }

    async init(model: GenerarComprobanteModel) {
        this.model = model;
        this.model.idsParaTimbrar = [];
        this.model.idsBuscar2doNivel = []
        this.model.resumen.aTimbrar = [];
        this.model.resumen.total = 0;
        const res = await this.viajeSvc.consultar({
            clienteId: this.model.idsBuscar[0],
            tipo: ConsultarViajeTipo.PorContrarecibosPadreHijo,
            contrarecibos: [],
            ordenesTrabajo: []
        });
        if (!res.status) {
            return;
        }

        let id: number = -1;
        this.items = Enumerable.from(res.data.datos).select((e: any) => {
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
                treeLevel
            };
        }).toArray();

        this.saldo = {
            cantidad: 1,
            precioUnidad: 1,
            retenciones: [],
            traslados: [],
            subTotal: res.data.subTotal,
            impuestosRetenidos: res.data.impuestosRetenidos,
            impuestosTrasladados: res.data.impuestosTrasladados,
            total: res.data.total
        };
        var _grid = this.grid.aureliaGrid;
        setTimeout(() => {
            _grid.resizerService.resizeGrid(10, { height: "34vh" });
            _grid.slickGrid.setSelectedRows([]);
        }, 10);
    }

    avanzar() {
        var rq = new MoveAction<GenerarComprobanteModel>();
        rq.from = this.name;
        rq.model = this.model;
        rq.to = "seleccionModoFacturacionViaje";
        this.ea.publish(FlowConstants.MOVE2, rq);
    }

    aureliaGridReady(aureliaGrid: AureliaGridInstance) {
        const self = this;
        this.grid.aureliaGrid = aureliaGrid;
        this.onSelectedRowsChanged = (e: SlickEventData, data: OnSelectedRowsChangedEventArgs) => {
            self.model.idsParaTimbrar = [];
            self.model.resumen.aTimbrar = [];
            self.saldoSel = {
                cantidad: 0,
                impuestosRetenidos: 0,
                impuestosTrasladados: 0,
                precioUnidad: 0,
                retenciones: [],
                subTotal: 0,
                total: 0,
                traslados: []
            };
            data.rows.forEach(index => {
                const item = self.grid.aureliaGrid.slickGrid.getDataItem(index);
                self.model.idsParaTimbrar.push(item.contrareciboViajeDetalleId);
                self.model.resumen.aTimbrar.push(item.folio)
                self.saldoSel.cantidad += item.cantidad;
                self.saldoSel.precioUnidad = item.precioUnidad;
                self.saldoSel.subTotal += item.subTotal;
                self.saldoSel.impuestosRetenidos += item.impuestosRetenidos;
                self.saldoSel.impuestosTrasladados += item.impuestosTrasladados;
                self.saldoSel.total += item.total;
            });
        };
        this.grid.aureliaGrid.slickGrid.onSelectedRowsChanged.subscribe(this.onSelectedRowsChanged)
    }
}
