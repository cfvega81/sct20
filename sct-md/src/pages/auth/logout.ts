const environment = require('../../../config/environment.json');
import { EventAggregator } from 'aurelia-event-aggregator';
import { AuthServices } from 'services/auth-services';
import { PLATFORM } from 'aurelia-pal';
import { Aurelia } from 'aurelia-framework';
import { inject } from 'aurelia-dependency-injection';

@inject(Aurelia, AuthServices, EventAggregator)
export class Logout {

    constructor(private aurelia: Aurelia, private authServices: AuthServices, private ea: EventAggregator) { }

    attached() {
        var self = this;
        self.authServices.logout().then(data => {
            if (data['status']) {
                self.ea.publish('notify', { type: 'success', message: 'Desconectado' });
            } else {
                self.ea.publish('notify', { type: 'alert', message: data['message'] });
            }
        }).catch(error => {
            self.ea.publish('notify', { type: 'alert', message: error });
        });
        setTimeout(() => {
            location.reload();
        }, 5000);
    }
}
