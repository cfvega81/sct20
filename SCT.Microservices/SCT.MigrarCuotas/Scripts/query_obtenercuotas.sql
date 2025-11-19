select
	distinct
	0 cuota_id
	, 0 folio
	, '' serie
	, 0 permiso_id 
	, sm.socio_id 
	, 0 fecha_registro_id
	, cast(pc.FechaCobro as time) hora_registro
	, pc.Concepto concepto
	, 0 tipo_cuota
	, pc.Cantidad importe
	, pc.Estatus estatus
	, '' token
	, pc.CuotaDetalleId alianza_id
from 
	PagoCuota pc
	inner join Socio s on pc.SocioId = s.SocioId
	inner join Camion c on pc.CamionId = c.CamionId
	inner join migraciones_socios sm on s.RFC = sm.rfc or replace(s.RazonSocial,'  ', ' ') = replace(sm.razon_social,'  ', ' ')
order by
	pc.CuotaDetalleId
;
