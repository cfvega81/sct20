import { inject } from 'aurelia-dependency-injection';
import { DialogController } from 'aurelia-dialog';

@inject(DialogController)
export class Edit {
    info: any;
    errors: any;
    constructor(private dc: DialogController) {

    }
    activate(data) {
        this.info = data.info;
        this.errors = data.errors;
    }
}
