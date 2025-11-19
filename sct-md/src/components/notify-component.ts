import AWN from "awesome-notifications";

type callbackFunctionType = (() => Promise<void>) | (() => void) | boolean;

export class NotifyComponent {
    notifier: any;

    constructor() {
        this.notifier = new AWN({
            labels: {
                tip: 'Consejo',
                info: 'Información',
                success: 'Éxito',
                warning: 'Advertencia',
                alert: 'Error',
                async: 'Cargando',
                confirm: 'Confirmación requerida',
                confirmOk: 'Aceptar',
                confirmCancel: 'Cancelar'
            },
            messages: {
                async: 'Por favor, espere...',
                "async-block": 'Cargando...'
            }
        });
    }

    tip(message: string) {
        this.notifier.tip(message);
    }

    info(message: string) {
        this.notifier.info(message);
    }

    success(message: string) {
        this.notifier.success(message);
    }

    warning(message: string) {
        this.notifier.warning(message);
    }

    error(message: string) {
        this.notifier.alert(message);
    }

    confirm(title: string, message: string, onOk: callbackFunctionType = false, onCancel: callbackFunctionType = false) {
        this.notifier.confirm(message, onOk, onCancel, { labels: { confirm: title, confirmOk: 'Si', confirmCancel: 'No' } });
    }

    confirmAsync(title: string, message: string): Promise<boolean> {
        return new Promise<boolean>((resolve, _reject) => {
            this.notifier.confirm(message, () => {
                resolve(true);
            }, () => {
                resolve(false);
            }, { labels: { confirm: title, confirmOk: 'Si', confirmCancel: 'No' } });
        });
    }

}
