using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Data;

internal class PaginatedData
{
    public async Task<PaginatedResponse<TResult>> GetPaginatedAsync<T, TResult>(IQueryable<T> query, PaginatedRequest request, Dictionary<string, string> aliases, Dictionary<string, string> operators, Expression<Func<T, TResult>> select)
    {
        try
        {
            var qTot = query;
            IEnumerable<PaginatedColumn> columns = request.Columns.Where(e => e.Searchable && !string.IsNullOrEmpty(e.Search.Value));
            foreach (PaginatedColumn col in columns)
            {
                string alias = aliases[col.Data] ?? string.Empty;
                alias = alias.Length > 0 ? (alias + ".") : alias;
                string operador = operators[col.Data];
                string strQuery = null;
                switch (operador)
                {
                    case "like":
                        foreach (var word in col.Search.Value.ToLower().Split("%", options: StringSplitOptions.RemoveEmptyEntries))
                        {
                            query = query.Where($"{alias}{col.Data}.ToLower().Contains(\"" + word + "\")");
                        }
                        break;
                    case "==":
                        strQuery = alias + col.Data + ".ToLower() == \"" + col.Search.Value.ToLower() + "\"";
                        break;
                    case "between":
                        {
                            DateTime dt = DateTime.MinValue;
                            if (DateTime.TryParse(col.Search.Value, out dt))
                            {
                                strQuery = alias + col.Data + " >= \"" + dt.ToString("yyyy-MM-dd") + "\" && " + alias + col.Data + " < \"" + dt.AddDays(1.0).ToString("yyyy-MM-dd") + "\"";
                            }
                            break;
                        }
                    default:
                        strQuery = alias + col.Data + " " + operador + " " + col.Search.Value.ToLower();
                        break;
                }
                if (!string.IsNullOrEmpty(strQuery) && operador != "like")
                {
                    query = query.Where(strQuery);
                }
            }
            var qFil = query;
            List<string> sort = new List<string>();
            foreach (PaginatedOrder order in request.Order)
            {
                string name = request.Columns[order.Column].Data;
                string alias2 = aliases[name] ?? string.Empty;
                alias2 = ((alias2.Length > 0) ? (alias2 + ".") : alias2);
                string _ord = ((order.Dir == "asc") ? "" : " desc");
                sort.Add(alias2 + name + _ord);
            }
            query = ((sort.Count != 1) ? query.OrderBy(sort.Aggregate((string a, string b) => a + ", " + b)) : query.OrderBy(sort[0]));

            bool more = false;

            int start = 0;
            bool hasStart = int.TryParse(request.Start, out start);

            int length = 0;
            bool hasLength = int.TryParse(request.Length, out length);

            if (hasStart && hasLength)
            {
                more = await query.Skip(start + length).AnyAsync();
            }

            var q = query.Select(select);
            if (hasStart)
            {
                q = q.Skip(start);
            }
            if (hasLength)
            {
                q = q.Take(length);
            }

            int recordsTotal = await qTot.CountAsync();
            int recordsFiltered = await qFil.CountAsync();
            TResult[] data = await q.ToArrayAsync();

            return new PaginatedResponse<TResult>
            {
                Draw = request.Draw,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal,
                Data = data,
                More = more
            };
        }
        catch
        {
            throw;
        }
    }

    public async Task<PaginatedResponse<JsonDocument>> GetPaginatedJsonAsync<TEntity>(IQueryable<TEntity> query, PaginatedRequest request, Expression<Func<TEntity, JsonDocument>> select)
    {
        try
        {
            int recordsTotal = await query.CountAsync();
            foreach (PaginatedColumn col in request.Columns.Where((PaginatedColumn e) => e.Searchable && !string.IsNullOrEmpty(e.Search.Value)))
            {
                IQueryable<TEntity> queryable = query;
                IQueryable<TEntity> queryable2 = queryable;
                if (queryable2 is IQueryable<FECatalog> catalog)
                {
                    var value = col.Search.Value.Trim().ToLower();
                    value = !value.EndsWith("%") ? $"{value}%" : value;
                    query = (IQueryable<TEntity>)catalog
                        .Where((FECatalog e) => EF.Functions.Like(e.Data.RootElement.GetProperty(col.Data).GetString().ToLower(), value));
                }
            }
            int recordsFiltered = await query.CountAsync();

            var q = query.Select(select);

            int start = 0;
            bool hasStart = int.TryParse(request.Start, out start);

            int length = 0;
            bool hasLength = int.TryParse(request.Length, out length);

            if (hasStart)
            {
                q = q.Skip(start);
            }

            if (hasLength)
            {
                q = q.Take(length);
            }

            JsonDocument[] data = await q.ToArrayAsync();
            return new PaginatedResponse<JsonDocument>
            {
                Draw = request.Draw,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal,
                Data = data
            };
        }
        catch
        {
            throw;
        }
    }
}
