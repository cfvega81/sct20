import { Aurelia, autoinject } from 'aurelia-framework';
import { Encryption } from 'components/encryption';
import { NotifyComponent } from 'components/notify-component';
import { AuthServices } from 'services/auth-services';

@autoinject()
export class Login {
    public authServices: AuthServices;
    error: string;
    email: string;
    pass: string;

    constructor(authServices: AuthServices, private aurelia: Aurelia, private nt: NotifyComponent, private encryption: Encryption) {
        this.authServices = authServices;
    }

    activate() {
        this.error = null;
        if (window.location.hash === "#/logout") {
            window.location.href = "#/";
        }
    }

    async login() {
        this.error = null;
        const pass = this.pass;
        this.pass = "";
        try {
            const result = await this.authServices.login({ email: this.email, pass: pass });
            if (this.authServices.isAuthenticated) {
                this.nt.success(result.message);
                setTimeout(() => {
                    location.reload();
                }, 500);
            } else {
                this.nt.warning(result.message);
            }
        } catch (error) {
            this.nt.error(error);
        }
    }
}
