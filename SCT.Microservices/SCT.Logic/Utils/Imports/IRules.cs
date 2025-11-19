using System;
using System.Linq.Expressions;

namespace SCT.Logic.Utils.Imports;

public interface IRules<TSource> where TSource : class
{
	Expression<Func<TSource, string>> ForUnique { get; }
}
