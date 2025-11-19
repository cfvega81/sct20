using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SCT.Common.Contracts;
using SCT.Common.Entities;

namespace SCT.Logic.Utils.Imports;

public class RelationSocioConcesion : BaseElement
{
	public RelationSocioConcesion(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "relation-socio-concesion";
	}

	public override Task GetData(ExcelPackage package, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override async Task GetData(ExcelWorksheet worksheet, Utf8JsonWriter jsonw)
	{
		initDicTypes();
		int start = (int)parameters["baseElement-startAttribute-value"];
		int end = (int)parameters["baseElement-endAttribute-value"];
		string socioColumn = GetAttribute<SocioAttribute>().GetValue<string>();
		string concesionColumn = GetAttribute<ConcesionAttribute>().GetValue<string>();
		List<SocioPermiso> relacion = new List<SocioPermiso>();
		int ndx = start;
		((IEnumerable<object>)ArrayList.Repeat(0, end - start).ToArray()).Select((Func<object, int>)delegate
		{
			object rfc = getCellValue(socioColumn, ndx, worksheet.Cells);
			object num = getCellValue(concesionColumn, ndx, worksheet.Cells);
			isValidRow(rfc, num, delegate
			{
				relacion.Add(new SocioPermiso
				{
					Permiso = new Permiso
					{
						Numero = num.ToString()
					},
					Socio = new Socio
					{
						Rfc = rfc.ToString()
					}
				});
			});
			ndx++;
			return 0;
		}).ToList();
		string token = parameters["token"].ToString();
        int.TryParse(parameters["token-auth"].ToString(), out int authId);
        List<string> rfcs = relacion.Select((SocioPermiso e) => e.Socio.Rfc).ToList();
		List<string> nums = relacion.Select((SocioPermiso e) => e.Permiso.Numero).ToList();
		var socios = await (from e in data.Query<Socio>()
			where rfcs.Contains(e.Rfc)
			select new { e.SocioId, e.Rfc }).ToListAsync();
		var permis = await (from e in data.Query<Permiso>()
			where nums.Contains(e.Numero)
			select new { e.PermisoId, e.Numero }).ToListAsync();
		List<SocioPermiso> socper = await data.Query<SocioPermiso>().ToListAsync();
		IEnumerable<SocioPermiso> q = from r in relacion
			join s in socios on r.Socio.Rfc equals s.Rfc
			join p in permis on r.Permiso.Numero equals p.Numero
			where !socper.Where((SocioPermiso e) => e.PermisoId == p.PermisoId && e.SocioId == s.SocioId).Any()
			select new SocioPermiso
			{
				PermisoId = p.PermisoId,
				SocioId = s.SocioId,
				Token = token,
				AuthorizationId = authId
			};
		await data.RegisterManyAsync(q.ToArray());
	}

	private void isValidRow(object rfc, object num, Action action)
	{
		if (rfc != null && num != null && !string.IsNullOrWhiteSpace(rfc.ToString()) && !string.IsNullOrWhiteSpace(num.ToString()))
		{
			action();
		}
	}

	private object getCellValue(string column, int row, ExcelRange range)
	{
		string cellStr = $"{column}{row}";
		ExcelRange cell = range[cellStr];
		if (cell.Value != null && !string.IsNullOrWhiteSpace(cell.Value.ToString()))
		{
			return cell.Value;
		}
		return null;
	}

	public override Task GetData(ExcelRange range, Utf8JsonWriter jsonw)
	{
		return Task.CompletedTask;
	}

	public override Task GetData<T>(T data)
	{
		return Task.CompletedTask;
	}
}
