export class upperCaseValueConverter {
    toView(value) {
        return (value || "").toUpperCase();
    }

    fromView(value) {
        return (value || "").toUpperCase();
    }
}

