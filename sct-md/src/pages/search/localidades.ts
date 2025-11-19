import { DialogController } from "aurelia-dialog";
import { EventAggregator } from "aurelia-event-aggregator";
import { inject } from "aurelia-framework";
import { PageBase } from "components/page-base";
import { Config, Configuration } from "components/config";
import { DataTableConfig, DataTableOptions, DataTables, DataTable_DefaultConverter } from "components/data-tables";

@inject(EventAggregator, DialogController, DataTables, Config)
export class Localidades extends PageBase {
    title: string = 'Busqueda de localidades';
    okLabel: string = 'Aceptar';
    cancelLabel: string = 'Cerrar';
    tableId = 'table-search-porte-letter-locations';
    selected: any;
    cfg: Configuration;
    version: string;
    estado: string;

    constructor(ea: EventAggregator, private dc: DialogController, private dt: DataTables, private config: Config) {
        super(ea, true);
        this.cfg = config.get();
    }

    activate(params) {
        this.version = params.version;
        this.estado = params.estado;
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
        config.onprerequest = (e, setting, data) => {
            if (this.estado) {
                data.columns[2].search.value = this.estado;
            }
        }
        config.options = {
            columnDefs: [
                { targets: "_all", visible: true, searchable: true, orderable: true },
            ],
            ajax: {
                url: `${this.cfg.apis.fe.getPaginated}/cfdi/${this.version}/loc`,
            },
            columns: [
                { data: 'code' },
                { data: 'name' },
                { data: 'parent_code' },
            ]
        };

        this.dt.init(config);
        super.attached();
    }
}
