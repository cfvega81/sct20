import { DialogController } from 'aurelia-dialog';

export class ChangePassword {
    static inject = [DialogController];
    model: any;
    errors: any;

    constructor(private controller: DialogController) {

    }

    activate(model) {
        this.model = model.info;
        this.errors = model.errors;
    }
}
