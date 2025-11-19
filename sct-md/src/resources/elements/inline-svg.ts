import { Config, Configuration } from 'components/config';
import { bindable, containerless, customElement, inject, inlineView } from 'aurelia-framework';
import { HttpClient } from 'aurelia-fetch-client';

@containerless()
@inlineView('<template></template>')
@customElement('inline-svg')
@inject(Element, HttpClient, Config)
export class InlineSvg {
   @bindable svg;
   cfg: Configuration;

   private el: HTMLElement;
   private http: HttpClient;

   constructor(el: HTMLElement, http: HttpClient, config: Config) {
      this.el = el;
      this.http = http;
      this.cfg = config.get();
   }

   svgChanged(svg) {
      if (svg) {
         var init: RequestInit = { mode: 'no-cors' };
         this.http.fetch(`${this.cfg.paths.img}/${svg}`, init)
            .then(response =>
               response.text())
            .then(response =>
               this.el.parentElement.innerHTML = response);
      }
   }

}
