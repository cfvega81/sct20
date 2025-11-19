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

public class RelationConcesionCamion : BaseElement
{
    public RelationConcesionCamion(XElement xElement, IData data)
        : base(xElement, data)
    {
        base.ElementName = "relation-concesion-camion";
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
        string camionColumn = GetAttribute<CamionAttribute>().GetValue<string>();
        string concesionColumn = GetAttribute<ConcesionAttribute>().GetValue<string>();
        List<PermisoCamion> relacion = new List<PermisoCamion>();
        int ndx = start;
        ArrayList.Repeat(0, end - start).ToArray().Select(e =>
        {
            object numCam = getCellValue(camionColumn, ndx, worksheet.Cells);
            object numPer = getCellValue(concesionColumn, ndx, worksheet.Cells);
            isValidRow(numCam, numPer, () =>
            {
                relacion.Add(new PermisoCamion
                {
                    Permiso = new Permiso { Numero = numPer.ToString() },
                    Camion = new Camion { Numero = numCam.ToString() }
                });
            });
            ndx++;
            return 0;
        }).ToList();
        List<string> numsCam = relacion.Select(e => e.Camion.Numero).ToList();
        List<string> numsPer = relacion.Select(e => e.Permiso.Numero).ToList();
        var camiones = await (from e in data.Query<Camion>()
                            where numsCam.Contains(e.Numero)
                            select new { e.CamionId, e.Numero }).ToListAsync();
        var permisos = await (from e in data.Query<Permiso>()
                            where numsPer.Contains(e.Numero)
                            select new { e.PermisoId, e.Numero }).ToListAsync();
        List<PermisoCamion> percam = await data.Query<PermisoCamion>().ToListAsync();
        IEnumerable<PermisoCamion> q = from r in relacion
                                      join c in camiones on r.Camion.Numero equals c.Numero
                                      join p in permisos on r.Permiso.Numero equals p.Numero
                                      where !percam.Where((PermisoCamion e) => e.PermisoId == p.PermisoId && e.CamionId == c.CamionId).Any()
                                      select new PermisoCamion
                                      {
                                          PermisoId = p.PermisoId,
                                          CamionId = c.CamionId
                                      };
        await data.RegisterManyAsync(q.ToArray());
    }

    private void isValidRow(object numCar, object numPer, Action action)
    {
        if (numCar != null && numPer != null && !string.IsNullOrWhiteSpace(numCar.ToString()) && !string.IsNullOrWhiteSpace(numPer.ToString()))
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
