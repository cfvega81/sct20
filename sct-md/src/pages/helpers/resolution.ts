export class Resolution {
   width: number;
   height: number;

   attached() {
      window.addEventListener("resize", this.resize);
   }

   resize() {
      this.width = 0;
      this.height = 0;
   }
}
