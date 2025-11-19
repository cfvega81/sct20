import { Router } from 'aurelia-router';
import { inject } from 'aurelia-dependency-injection';

@inject(Router)
export class Settings {
    constructor(private router: Router) {

    }

    moveTo(route: string) {
        this.router.navigateToRoute(route);
    }
}
