export class lowerCaseValueConverter {
    toView(value) {
        return (value || "").toLowerCase();
    }

    fromView(value) {
        return (value || "").toLowerCase();
    }
}
