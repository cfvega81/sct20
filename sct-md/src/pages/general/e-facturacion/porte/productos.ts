import { inject } from 'aurelia-dependency-injection';
import { Config, Configuration } from 'components/config';
import { DataTable_DefaultConverter, DataTables } from "components/data-tables";
let $ = window["$"];

@inject(DataTables, Config)
export class Productos {
    tableId = "productos-catalogo";
    cfg: Configuration;
    version = "3.1";

    constructor(private dt: DataTables, config: Config) {
        this.cfg = config.get();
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
                    url: `${this.cfg.apis.fe.getPaginated}/port/${this.version}/prod`
                },
                columns: [
                    { data: 'code' },
                    { data: 'name' },
                    { data: 'sinonyms' }
                ]
            }
        });
    }

    detached() {
        this.dt.destroy();
    }
}
