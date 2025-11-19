using System;
using System.Linq;
using System.Linq.Dynamic.Core;

namespace SCT.Data;

public static class BaseDataExtension
{
	public static IQueryable<T> WhereD<T>(this IQueryable<T> me, string property, object value) where T : class
	{
		return me.Where(property, value);
	}

	public static IQueryable<T> SelectD<T>(this IQueryable<T> me, string property) where T : class
	{
		return me.Select<T>(property, Array.Empty<object>());
	}
}
