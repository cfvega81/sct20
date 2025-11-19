import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { DataTableConfig, DataTableOptions, DataTables, DataTable_DefaultConverter } from "components/data-tables";
import { PageBase } from "components/page-base";

@inject(EventAggregator, DialogController, DataTables, Config)
export class Impuesto extends PageBase {
    title: string = 'Busqueda de impuestos';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    tableId = 'table-search-taxes';
    selected: any;
    cfg: Configuration;
    version: string;

    constructor(ea: EventAggregator, private dc: DialogController, private dt: DataTables, private config: Config) {
        super(ea, true);
        this.cfg = config.get();
    }

    activate(params) {
        this.version = params.version;
    }

    attached(): void {
        let self = this;
        let config = new DataTableConfig();
        config.context = this;
        config.onSelected = function (e, dt, type, indexes) { self.selected = dt.rows(indexes).data()[0]; };
        config.onDeselected = function (e, dt, type, indexes) { self.selected = null; };
        config.tableId = this.tableId;
        config.options = new DataTableOptions();
        config.onloadcomplete = DataTable_DefaultConverter;
        config.options = {
            columnDefs: [
                { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
                url: `${this.cfg.apis.fe.getPaginated}/cfdi/${this.version}/imp`,
            },
            columns: [
                { data: 'code' },
                { data: 'name' },
                { data: 'retention' },
                { data: 'translate' },
            ]
        };

        this.dt.init(config);
        super.attached();
    }
}
