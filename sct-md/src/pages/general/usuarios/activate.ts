import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';

@inject(DialogController)
export class Activate {
    info: any;
    constructor(private dc: DialogController) {

    }
    activate(data) {
        this.info = data;
    }
}
