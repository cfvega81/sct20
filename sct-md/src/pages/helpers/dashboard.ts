import { NumberFormat } from 'components/number-format';
import { DashServices } from 'services/dash-services';
import { inject } from 'aurelia-dependency-injection';
import { MyChart2D } from "components/my-chart";

@inject(DashServices)
export class Dashboard {
    private facturacionId = "facturacionChart";
    cuotas: string;
    viajes: string;
    repeat = true;
    timeout = 1000 * 30;

    constructor(private service: DashServices) {

    }

    activate() {
        this.repeat = true;
    }

    attached() {
        (async _ => await this.refreshDasboards())();
    }

    deactivate() {
        this.repeat = false;
    }

    async refreshDasboards() {
        if (this.repeat) {
            let mes = new Date().getMonth();
            let anio = new Date().getFullYear();
            var c = new MyChart2D(this.facturacionId);

            var reqFac = this.service.facturacion();
            var reqCuo = this.service.facturacionCuotas(mes, anio);
            var reqVia = this.service.facturacionViajes(mes, anio);

            var result = await Promise.all([reqFac, reqCuo, reqVia]);

            c.create(result[0].data);
            this.cuotas = NumberFormat.Execute(result[1].data, '$', 2);
            this.viajes = NumberFormat.Execute(result[2].data, '$', 2);
        }
        var self = this;
        window.setTimeout(async () => { await this.refreshDasboards.call(self); }, this.timeout);
    }
}
