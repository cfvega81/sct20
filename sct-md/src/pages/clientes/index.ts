import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';
import { PageBase } from 'components/page-base';
import { EventAggregator } from 'aurelia-event-aggregator';
import { DataTables } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { DialogService } from 'aurelia-dialog';
import { Edit } from './edit';
import { Suspend } from './suspend';
import { Activate } from './activate';
import { PLATFORM } from 'aurelia-framework';
PLATFORM.moduleName("./edit");
PLATFORM.moduleName("./suspend");
PLATFORM.moduleName("./activate");

@inject(DataTables, Router, Config, EventAggregator, DialogService)
export class Index extends PageBase {
    tableId = 'clientes-table';
    cfg: Configuration;
    selected: any;

    constructor(private dt: DataTables, private router: Router, config: Config, ea: EventAggregator, private ds: DialogService) {
        super(ea);
        this.cfg = config.get();
    }

    attached() {
        const self = this;

        const fnRenderEstatus = function (data, type) {
            if (type === "display") {
                let title = data ? 'Activo' : 'Suspendido';
                let className = data ? 'check-circle text-success' : 'ban text-danger';
                return `<em class='fas fa-fw fa-${className}' title="${title}"></em>`;
            }
            return data;
        };

        this.dt.init({
            tableId: this.tableId,
            context: this,
            options: {
                columnDefs: [
                    { targets: "_all", visible: true, searchable: true, orderable: true },
                ],
                ajax: {
                    url: this.cfg.apis.cliente.getPaginated
                },
                columns: [
                    { data: 'razonSocial' },
                    { data: 'rfc' },
                    { data: 'atencion' },
                    { data: 'telefono' },
                    { data: 'status', render: fnRenderEstatus },
                ]
            },
            onSelected: function (e, dt, type, indexes) {
                self.selected = dt.rows(indexes).data()[0];
            },
            onDeselected: function (e, dt, type, indexes) {
                self.selected = null;
            },
        });
    }

    add() {
        this.router.navigateToRoute('clientes-add');
    }

    async edit() {
        const win = await this.ds.open({ viewModel: Edit, model: this.selected.clienteId, lock: true }).whenClosed();
        if (win.wasCancelled) {
            this.notify('warning', 'Acción cancelada.');
        }
        this.selected = null;
        this.dt.refresh();
    }

    async suspend() {
        const win = await this.ds.open({ viewModel: Suspend, model: this.selected.clienteId, lock: true }).whenClosed();
        if (win.wasCancelled) {
            this.notify('warning', 'Acción cancelada.');
            return;
        }
        this.selected = null;
        this.dt.refresh();
    }

    async reactivate() {
        const win = await this.ds.open({ viewModel: Activate, model: this.selected.clienteId, lock: true }).whenClosed();
        if (win.wasCancelled) {
            this.notify('warning', 'Acción cancelada.');
            return;
        }
        this.selected = null;
        this.dt.refresh();
    }
}
