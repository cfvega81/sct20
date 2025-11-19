import { DialogService } from "aurelia-dialog";
import { autoinject } from "aurelia-framework";
import { MonitorCancelacion } from "../monitor-cancelacion";

@autoinject 
export class VerMonitorCancelacionDetalle 
{
   constructor(private readonly ds: DialogService) {}   

   async execute(selected: any): Promise<any> {
      const pageResponse = await this.ds
         .open({
            viewModel: MonitorCancelacion,
            model: selected,
            lock: true
         })
         .whenClosed();

      return pageResponse.output;
   }
}
