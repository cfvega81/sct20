export abstract class ValidateModelBase {
    static validateProperty(modelo: any, propName: string, errors: any, errorMessage, validate: Function): void {
        var props = propName.split('.');
        switch (props.length) {
            case 1:
                if (!modelo[propName] || !validate()) {
                    errors[propName] = errorMessage;
                    errors.fail = true;
                };
                break;
            case 2:
                if (!modelo[props[0]][props[1]] || !validate()) {
                    errors[propName] = errorMessage;
                    errors.fail = true;
                };
                break;
        }
    }

    static showErrors(errors: any, notify: Function) {
        delete errors.fail;
        for (const propName in errors) {
            if (Object.prototype.hasOwnProperty.call(errors, propName)) {
                const value = errors[propName];
                notify(value);
            }
        }
    }
}