select
	distinct
	0 caja_id
	, pc.FechaPago fecha_registro_id
	, cast(pc.FechaPago as time) hora_registro
	, '' token
	, pc.Cantidad - pc.Descuento importe
	, pc.Concepto concepto
	, pc.CuotaDetalleId alianza_id
from 
	PagoCuota pc
	inner join Socio s on pc.SocioId = s.SocioId
	inner join socios_migracion sm on s.RazonSocial = sm.fname
where
	pc.Pagado = 1
	and pc.FechaPago is not null
    and pc.FechaCobro >= '2013-01-01';
