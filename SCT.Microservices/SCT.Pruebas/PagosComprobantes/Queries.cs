using System;
using System.Collections.Generic;
using System.Text;

namespace SCT.Pruebas.PagosComprobantes
{
    internal class Queries
    {
        public const string Consulta = @"
            select
	            uuid, folio, 
	            sub_total, 	
	            sub_total::numeric(18,2) sub_total_r,  
	            impuestos_trasladados, 	
	            impuestos_trasladados::numeric(18,2) impuestos_trasladados_r, 
	            impuestos_retenidos, 	
	            impuestos_retenidos::numeric(18,2) impuestos_retenidos_r, 
	            total,	
	            total::numeric(18,2) total_r
            from
	            comprobantes
            where
	            folio in (
                    '30562','30944','30945','30946','30947','30948','30949','30950','30951',
                    '30952','30953','30954','30956','30957','30958','30959','30960','30961',
                    '30962','30963','30964','30965','30966','30967','30968','30969','30970',
                    '30971','30972','30973','30974','30975','30976','30977','30978','30979',
                    '30980','30981','30982','30983','30984','30985','30986','30987','30988',
                    '30989','30990','30991','30992','30993','30994','30995','31006','31055',
                    '31057','31060','31061','31063','31064','31067','31068','31073','31074',
                    '31075','31076','31077','31078','31079','31086')
            order by 
                folio";

        public const string Consulta_02 = @"
            select
	            uuid, folio, 
	            sub_total, 	
	            sub_total::numeric(18,2) sub_total_r,  
	            impuestos_trasladados, 	
	            impuestos_trasladados::numeric(18,2) impuestos_trasladados_r, 
	            impuestos_retenidos, 	
	            impuestos_retenidos::numeric(18,2) impuestos_retenidos_r, 
	            total,	
	            total::numeric(18,2) total_r
            from
	            comprobantes
            where
	            folio in 	
	            (
		            '32736','32735','32734','32733','32676','32684',
		            '32754','32755','31357','31961','31729','32758'
	            )
            order by 
	            folio";
    }
}
