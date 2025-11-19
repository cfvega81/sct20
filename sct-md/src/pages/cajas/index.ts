import { DialogService } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject, PLATFORM } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { DataTables, DataTable_CurrencyConverter, DataTable_DateConverter, DataTable_TimeStampConverter, DataTable_TipoMovimientoCajaConverter } from "components/data-tables";
import { PageBase } from "components/page-base";
import { CajaServices } from "services/caja-services";
import { Register } from "./register";
PLATFORM.moduleName("./register");

@inject(EventAggregator, DialogService, DataTables, Config, CajaServices)
export class Index extends PageBase {
    tableId: string = "dtCajas";
    cfg: Configuration;
    saldoCaja: number;

    constructor(ea: EventAggregator, private ds: DialogService, private dt: DataTables, config: Config, private cajaSvc: CajaServices) {
        super(ea, false);
        this.cfg = config.get();
    }

    async attached() {
        this.setActions({
            context: this,
            canExecute: () => true,
            textOk: "Registrar movimiento de Caja",
            ok: this.registrarCaja,
            style: 'primary'
        });
        await this.initSaldo();
        await this.initDt();
    }

    async initSaldo() {
        try {
            const res = await this.cajaSvc.obtenerSaldo();
            if (!res.status) {
                this.warning(res.message);
                return;
            }
            this.saldoCaja = res.data;
        } catch (ex) {
            this.alert(ex);
        }
    }

    async initDt() {
        var self = this;
        this.dt.init({
            tableId: this.tableId,
            onSelected: function (e, dt, type, indexes) {
                //self.selected = dt.rows(indexes).data()[0];
            },
            onDeselected: function (e, dt, type, indexes) {
                //self.selected = null;
            },
            context: this,
            options: {
                columnDefs: [
                    { targets: [1, 4], visible: true, searchable: false, orderable: false },
                    { targets: "_all", visible: true, searchable: true, orderable: true },
                ],
                ajax: {
                    url: this.cfg.apis.caja.getPaginated
                },
                columns: [
                    { data: 'fecha', render: DataTable_DateConverter },
                    { data: 'hora', render: DataTable_TimeStampConverter },
                    { data: 'tipo', render: DataTable_TipoMovimientoCajaConverter },
                    { data: 'concepto' },
                    { data: 'importe', render: DataTable_CurrencyConverter }
                ]
            }
        });
        super.attached();
    }

    async registrarCaja() {
        const page = await this.ds.open({ viewModel: Register, model: {}, lock: true }).whenClosed();
        await this.initSaldo();
        this.dt.refresh();
    }

    detached() {
        this.clearActions();
    }
}