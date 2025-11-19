import numeral from "numeral";

export function ToUpper(event: KeyboardEvent) {
   const input = event.target as HTMLInputElement;
   input.value = input.value.toUpperCase();
}

export function ToLower(event: KeyboardEvent) {
   const input = event.target as HTMLInputElement;
   input.value = input.value.toLowerCase();
}

export function ToNothing(_event: KeyboardEvent) {
   console.debug("Nothing");
}

export class CurrencyHandler {
   specialFn = {
      Backspace: this.backspace,
      Tab: this.tab,
      Delete: this.delete,
   };

   isInteger = true;
   posDecimal = 0;

   constructor(
      private context: any,
      private onValueChanged: (v: number, i: number) => void,
      private maxLength = 10,
      private decimals = 2,
      private format = "0,0."
   ) {
      this.format = `${format}${"".padStart(decimals, "0")}`;
   }

   onKeyDown(event: KeyboardEvent): boolean {
      const element = event.target as HTMLInputElement;
      if (!event.key.match("[.0-9]") && !(event.key == "Tab")) {
         event.preventDefault();
      } else if (element.value.length >= this.maxLength) {
         event.preventDefault();
      }
      return true;
   }

   onKeyPress(event: KeyboardEvent): any {
      switch (event.key) {
         case ".":
            this.isInteger = false;
            return;
         default:
            break;
      }
      const element = event.target as HTMLInputElement;
      const currentValue = numeral(element.value).value();
      const digit = parseInt(event.key);
      const integerPart = this.getInteger(currentValue, digit);
      const decimalPart = this.getDecimal(currentValue, digit);
      element.value = numeral(integerPart).add(decimalPart).format(this.format);
   }

   onKeyUp(event: KeyboardEvent): any {
      const element = event.target as HTMLInputElement;
      const specialFn = this.specialFn[event.key];
      if (specialFn && specialFn.call(this, event)) {
         return event;
      }
      const dataAtt = element.attributes.getNamedItem("data-index");
      const index = (dataAtt || {}).nodeValue;
      const newValue = numeral(element.value).value();
      this.onValueChanged.call(this.context, newValue, index);
      return event.NONE;
   }

   getInteger(value: number, digit: number): number {
      const intPart = Math.trunc(value);
      if (!this.isInteger) return intPart;
      return numeral(intPart * 10)
         .add(digit)
         .value();
   }

   getDecimal(value: number, digit: number): number {
      if (this.isInteger || this.posDecimal >= this.decimals) {
         return numeral(`0.${`${value}`.split(".")[1] || "0"}`).value();
      }
      const res = numeral(value).format(this.format);
      const dec1 = `${res}`.split(".")[1] || "";
      const dec2 = `${dec1.substring(
         0,
         this.posDecimal
      )}${digit}${dec1.substring(this.posDecimal + 1)}`;
      this.posDecimal++;
      return numeral(`0.${dec2}`).value();
   }

   restNumber(value: number): number {
      const valueStr = `${value}`;
      const newValue = numeral(
         valueStr.substring(0, valueStr.length - 1)
      ).value();
      return newValue;
   }

   restDecNumber(value: number): number {
      const valueStr = `${value.toString().split(".")[1] || "0"}`.padEnd(
         this.decimals,
         "0"
      );
      const newValueStr = `0.${valueStr.substring(
         0,
         this.posDecimal - 1
      )}0`.padEnd(this.decimals, "0");
      const newValue = numeral(newValueStr).value();
      return newValue;
   }

   tab(_event: KeyboardEvent): boolean {
      return true;
   }

   backspace(event: KeyboardEvent): boolean {
      if (this.posDecimal == 0) this.isInteger = true;
      const element = event.target as HTMLInputElement;
      const currentValue = numeral(element.value).value();
      const intPart = Math.trunc(currentValue);
      const decPart = numeral(currentValue).add(-intPart).value();
      const intPar2 = this.isInteger ? this.restNumber(intPart) : intPart;
      const decPar2 = !this.isInteger ? this.restDecNumber(decPart) : decPart;
      element.value = numeral(intPar2 + decPar2).format(this.format);
      if (this.posDecimal > 0) {
         this.posDecimal--;
      }
      return false;
   }

   delete(event: KeyboardEvent): boolean {
      const element = event.target as HTMLInputElement;
      element.value = numeral(0).format(this.format);
      this.isInteger = true;
      this.posDecimal = 0;
      return false;
   }
}

export class NumericHandler {
   specialFn = {
      Backspace: this.backspace,
      Tab: this.tab,
      Delete: this.delete,
   };

   isInteger = true;

   constructor(
      private context: any,
      private onValueChanged: (v: number, i: number) => void,
      private maxLength = 20,
      private format = "0"
   ) {
      this.format = `${format}`;
   }

   onKeyDown(event: KeyboardEvent): boolean {
      const element = event.target as HTMLInputElement;
      if (!event.key.match("[0-9]") && !(event.key == "Tab")) {
         event.preventDefault();
      } else if (element.value.length >= this.maxLength) {
         event.preventDefault();
      }
      return true;
   }

   onKeyPress(event: KeyboardEvent): any {
      const element = event.target as HTMLInputElement;
      const currentValue: number = numeral(element.value).value();
      const digit = parseInt(event.key);
      const integerPart = this.getInteger(currentValue, digit);
      const newValue = integerPart;
      element.value = numeral(newValue).format(this.format);
   }

   onKeyUp(event: KeyboardEvent): any {
      const element = event.target as HTMLInputElement;
      const specialFn = this.specialFn[event.key];
      if (specialFn && specialFn.call(this, event)) {
         return event;
      }
      const dataAtt = element.attributes.getNamedItem("data-index");
      const index = (dataAtt || {}).nodeValue;
      this.onValueChanged.call(
         this.context,
         numeral(element.value).value(),
         index
      );
      return event.NONE;
   }

   getInteger(value: number, digit: number): number {
      const intPart = Math.trunc(value);
      if (!this.isInteger) return intPart;
      return numeral(intPart * 10)
         .add(digit)
         .value();
   }

   restNumber(value: number): number {
      const valueStr = `${value}`;
      const newValue = numeral(
         valueStr.substring(0, valueStr.length - 1)
      ).value();
      return newValue;
   }

   tab(_event: KeyboardEvent): boolean {
      return true;
   }

   backspace(event: KeyboardEvent): boolean {
      const element = event.target as HTMLInputElement;
      const currentValue = numeral(element.value).value();
      const intPart = Math.trunc(currentValue);
      const intPar2 = this.isInteger ? this.restNumber(intPart) : intPart;
      element.value = numeral(intPar2).format(this.format);
      return false;
   }

   delete(event: KeyboardEvent): boolean {
      const element = event.target as HTMLInputElement;
      element.value = numeral(0).format(this.format);
      return false;
   }
}
