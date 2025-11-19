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

public class RelationSocioCamion : BaseElement
{
	public RelationSocioCamion(XElement xElement, IData data)
		: base(xElement, data)
	{
		base.ElementName = "relation-socio-camion";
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
		string camionColumn = GetAttribute<CamionAttribute>().GetValue<string>();
		List<SocioCamion> relacion = new List<SocioCamion>();
		int ndx = start;
		((IEnumerable<object>)ArrayList.Repeat(0, end - start).ToArray()).Select((Func<object, int>)delegate
		{
			object rfc = getCellValue(socioColumn, ndx, worksheet.Cells);
			object num = getCellValue(camionColumn, ndx, worksheet.Cells);
			isValidRow(rfc, num, delegate
			{
				relacion.Add(new SocioCamion
				{
					Camion = new Camion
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
		List<string> rfcs = relacion.Select((SocioCamion e) => e.Socio.Rfc).ToList();
		List<string> nums = relacion.Select((SocioCamion e) => e.Camion.Numero).ToList();
		var socios = await (from e in data.Query<Socio>()
			where rfcs.Contains(e.Rfc)
			select new { e.SocioId, e.Rfc }).ToListAsync();
		var permis = await (from e in data.Query<Camion>()
			where nums.Contains(e.Numero)
			select new { e.CamionId, e.Numero }).ToListAsync();
		List<SocioCamion> soccam = await data.Query<SocioCamion>().ToListAsync();
		IEnumerable<SocioCamion> q = from r in relacion
			join s in socios on r.Socio.Rfc equals s.Rfc
			join c in permis on r.Camion.Numero equals c.Numero
			where !soccam.Where((SocioCamion e) => e.CamionId == c.CamionId && e.SocioId == s.SocioId).Any()
			select new SocioCamion
			{
				CamionId = c.CamionId,
				SocioId = s.SocioId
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
