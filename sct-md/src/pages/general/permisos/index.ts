import { inject } from 'aurelia-dependency-injection';
import { EventAggregator } from 'aurelia-event-aggregator';
import { Router } from 'aurelia-router';
import { Utilities } from 'components/utilities';
import { AuthServices } from 'services/auth-services';
import { EmployeeServices } from 'services/employee-services';
const textHelp = require("helps/permisos.md").default;

@inject(Router, EventAggregator, EmployeeServices, AuthServices)
export class Index {
    tableId: 'permisos-table';
    employees: Array<any>;
    permissions: Array<any>;

    constructor(private router: Router, private ea: EventAggregator, private employeeServices: EmployeeServices, private authServices: AuthServices) {
        (async () => await this.init())();
    }

    async init() {
        this.ea.publish("wait", { isVisible: true, title: "Obteniendo empleados", comment: "Espere mientras se obtienen los empleados." });
        const employees = await this.employeeServices.getAll();
        this.ea.publish('wait', { isVisible: false });
        if (employees.status) {
            this.employees = employees.data.map(e => {
                e.fullname = `${e.firstname} ${e.lastnameF} ${e.lastnameM}`;
                return e;
            });
        }
        this.permissions = [{ description: "No se ha seleccionado un usuario. " }];
    }

    activate() {
        this.ea.publish("show-help", { textHelp: textHelp });
    }

    deactivate() {
        this.ea.publish("destroy-help");
    }

    onSelect = async (item: any) => {
        const status = item.selected ?? false;
        this.employees.map(e => { e.selected = false; });
        item.selected = !status;
        if (item.selected) {
            this.ea.publish("wait", { isVisible: true, title: "Obteniendo permisos", comment: "Espere mientras se obtienen los permisos del empleado seleccionado." });
            const permissions = await this.authServices.getPermissions(item.userId);
            this.ea.publish('wait', { isVisible: false });
            if (permissions.status) {
                if (permissions.data.length) {
                    this.permissions = permissions.data.sort(Utilities.routeDescriptionSort);
                } else {
                    this.permissions = [{ description: "No tiene permisos asignados. " }];
                }
            }
        } else {
            this.permissions = [{ description: "No se ha seleccionado un usuario. " }];
        }
    }
}
