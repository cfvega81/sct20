import { inject } from 'aurelia-dependency-injection';
import { DataTables, DataTable_DefaultConverter } from "components/data-tables";
import { Config, Configuration } from 'components/config';
import { observable } from 'aurelia-framework';
let $ = window["$"];

@inject(DataTables, Config)
export class Productos {
    tableId = "productos-catalogo";
    @observable versionCfdi = "3.3";
    cfg: Configuration;
    initialized: boolean;

    constructor(private dt: DataTables, config: Config) {
        this.cfg = config.get();
    }

    versionCfdiChanged() {
        if (this.initialized) {
            this.dt.refreshUrl(`${this.cfg.apis.fe.getPaginated}/cfdi/${this.versionCfdi}/pro`);
        }
    }

    attached() {
        this.dt.init({
            tableId: this.tableId,
            context: this,
            onloadcomplete: DataTable_DefaultConverter,
            options: {
                columnDefs: [
                    { targets: "_all", visible: true, searchable: true, orderable: true }
                ],
                ajax: {
                    url: `${this.cfg.apis.fe.getPaginated}/cfdi/${this.versionCfdi}/pro`
                },
                columns: [
                    { data: 'code' },
                    { data: 'name' },
                    { data: 'iva' },
                    { data: 'ieps' },
                    { data: 'sinonyms' }
                ]
            }
        });
        this.initialized = true;
    }

    detached() {
        this.dt.destroy();
    }
}