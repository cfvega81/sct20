import { autoinject } from "aurelia-framework";
import { Config, Configuration } from "components/config";
import { DataTables } from "components/data-tables";

@autoinject
export class BancoTableComponent {
    tableId = 'bancos-table';
    cfg: Configuration;

    constructor(private dt: DataTables, config: Config) {
        this.cfg = config.get();
    }

    init(context: any, onSelected: Function, onDeselected: Function) {
        this.dt.init({
            tableId: this.tableId,
            onSelected: function (e, dt, type, indexes) {
                const selected = dt.rows(indexes).data()[0];
                onSelected.call(context, selected);
            },
            onDeselected: function (e, dt, type, indexes) {
                onDeselected.call(context);
            },
            context: this,
            options: {
                columnDefs: [
                    { targets: "_all", visible: true, searchable: true, orderable: true },
                ],
                ajax: {
                    url: this.cfg.apis.banco.getPaginated
                },
                columns: [
                    { data: 'nombre' },
                    { data: 'cuenta' },
                    {
                        data: 'estatus', name: 'email', render: function (data, type) {
                            if (type === "display") {
                                let title = data ? 'Activo' : 'Suspendido';
                                let className = data ? 'check-circle text-success' : 'ban text-danger';
                                return `<em class='fas fa-fw fa-${className}' title="${title}"></em>`;
                            }
                            return data;
                        }
                    }
                ]
            }
        });
    }

    refresh() {
        var self = this;
        setTimeout(() => {
            self.dt.refresh();
        }, 500);
    }
}