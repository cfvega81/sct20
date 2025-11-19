import { EventAggregator } from "aurelia-event-aggregator";
import { OperacionEnum } from "models/viajes";
import { ViajeServices } from "services/viaje-services";
import { Notificacion } from "components/notifier";

export class ValidarBoletaCustomAttribute {
    static inject = [Element, ViajeServices, EventAggregator];

    onChange: any;

    constructor(private element: Element, private viajeSvc: ViajeServices, private ea: EventAggregator) {

    }

    attached() {
        const self = this;

        this.onChange = async (ev: Event) => {
            const response = await self.viajeSvc.hacerOperacion(OperacionEnum.ValidarBoletaDisponible, {
                modelo: {
                    boleta: parseInt((self.element as HTMLInputElement).value)
                }
            });
            if (!response.status) {
                const options = new Notificacion;
                options.message = response.message;
                options.type = 'alert';
                self.ea.publish('notify', options);
                return;
            }
            if (!response.modelo.estaDisponible) {
                const options = new Notificacion;
                options.message = `La boleta con número ${response.modelo.boleta} ya fue utilizada.`;
                options.type = 'warning';
                self.ea.publish('notify', options);
                (self.element as HTMLInputElement).value = '';
            }
        };

        this.element.addEventListener('change', this.onChange);
    }

    detached() {
        this.element.removeEventListener('change', this.onChange);
    }
}