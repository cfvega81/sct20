using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Contracts;
using SCT.Common.Entities;
using SCT.Common.Models;
using SCT.Common.Models.Data;

namespace SCT.Logic.Utils.Generadores;

public class GeneradorCuotaAlgunosSocios : IGeneradorCuota
{
	public async IAsyncEnumerable<Cuota> Generacion(GenerarCuotaModel model, ISCTData data)
	{
        var ids = model.Ids.ToList();

        var q = from sp in data.ObtenerSocioPermisoAsync()
			where ids.Contains(sp.SocioId)
			select new { sp.SocioId, sp.PermisoId, sp.Numero, sp.Indice };

		q = model.Dimension switch
        {
			CuotaDimension.Por_Socio => q.Where(e => e.Indice == 1), 
			CuotaDimension.Por_Concesion => q, 
			CuotaDimension.No_Especificado => q, 
			_ => q, 
		};

		await foreach (DimensionFecha fecha in data.ObtenerRangoFechasAsync(model.FechaInicial, (model.Periodo == CuotaPeriodo.Unico) ? model.FechaInicial : model.FechaFinal.Value))
		{
			var qlo = q.AsQueryable();
			if (model.Tipo == CuotaTipo.Ordinaria)
			{
				qlo = from e in q
					join f in data.ObtenerPermisosSinCuotaOrdinaria(fecha) on e.PermisoId equals f.PermisoId
					select e;
			}
			foreach (var sp2 in await qlo.ToListAsync())
			{
				yield return new Cuota
				{
					PermisoId = sp2.PermisoId,
					SocioId = sp2.SocioId,
					FechaRegistroId = fecha.DimensionFechaId,
					HoraRegistro = DateTime.Now.TimeOfDay,
					Concepto = ((model.Tipo == CuotaTipo.Ordinaria) ? $"Cuota ordinaria de la concesión {sp2.Numero} correspondiente al mes de {fecha.MesNombre} del año {fecha.Anio}" : model.Concepto),
					TipoCuota = model.Tipo,
					Importe = model.Importe,
					Estatus = CuotaEstatus.Generada
				};
			}
		}
	}
}
