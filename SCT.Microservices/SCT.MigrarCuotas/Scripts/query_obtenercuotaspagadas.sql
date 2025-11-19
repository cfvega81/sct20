select
	0 cuota_pagada_id
	, 0 recibo_cuota_id
	, 0 folio
	, '' serie
	, pc.CuotaDetalleId cuota_id
	, pc.Cantidad importe
	, pc.Descuento descuento
	, pc.Cantidad - pc.Descuento total
	, pc.Estatus estatus
	, 0 authorization_id
	, 0 caja_id
from 
	PagoCuota pc
	inner join Socio s on pc.SocioId = s.SocioId
	inner join socios_migracion sm on s.RazonSocial = sm.fname
where
	pc.Pagado = 1
	and pc.FechaPago is not null;
