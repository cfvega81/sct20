import { inject } from 'aurelia-dependency-injection';
import { DataTables, DataTable_DateTimeConverter } from "components/data-tables";
import { Config } from 'components/config';
const $ = require('jquery');

@inject(DataTables, Config)
export class Log {
    tableId = 'logs-table';
    cfg: any;

    constructor(private dt: DataTables, config: Config) {
        this.cfg = config.get();
    }

    attached() {
        this.dt.init({
            tableId: this.tableId,
            context: this,
            options: {
                columnDefs: [
                    { targets: 2, render: DataTable_DateTimeConverter('YYYY-MM-DDTHH:mm:ss.SSSSSSZ', 'DD MMM YYYY HH:mm:ss', 'es') },
                    { targets: "_all", visible: true, searchable: true, orderable: true },
                ],
                ajax: {
                    url: this.cfg.apis.logger.getPaginated
                },
                columns: [
                    { data: 'token' },
                    { data: 'email' },
                    { data: 'loggedOn' },
                    { data: 'category' },
                    { data: 'action' },
                    { data: 'description' }
                ]
            }
        });
    }
}
