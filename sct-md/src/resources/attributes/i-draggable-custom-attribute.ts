import { bindingMode } from "aurelia-binding";
import { inject } from "aurelia-dependency-injection";
import { bindable } from "aurelia-templating";
const interact = require('interactjs');

@inject(Element)
export class IDraggableCustomAttribute {
   @bindable({ defaultBindingMode: bindingMode.oneTime }) options;

   constructor(private element: Element) {

   }

   attached() {
      interact(this.element)
         .draggable(Object.assign({}, this.options || {}))
         .on('dragstart', (event) => this.dispatch('i-dragstart', event))
         .on('dragmove', this.onDragMove)
         .on('draginertiastart', (event) => this.dispatch('i-draginertiastart', event))
         .on('dragend', (event) => this.dispatch('i-dragend', event))
         ;
   }

   dispatch(name: any, data: any) {
      this.element.dispatchEvent(
         new CustomEvent(name, {
            bubbles: true,
            detail: data
         })
      );
   }

   onDragMove(event: any) {
      const target = event.target;

      // keep the dragged position in the data-x/data-y attributes
      const x = (parseFloat(target.getAttribute('data-x')) || 0) + event.dx;
      const y = (parseFloat(target.getAttribute('data-y')) || 0) + event.dy;

      // translate the element
      target.style.webkitTransform =
         target.style.transform =
         'translate(' + x + 'px, ' + y + 'px)';

      // update the posiion attributes
      target.setAttribute('data-x', x);
      target.setAttribute('data-y', y);
   }
}