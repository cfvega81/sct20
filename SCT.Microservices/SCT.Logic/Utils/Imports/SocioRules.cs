using System;
using System.Linq.Expressions;
using SCT.Common.Entities;

namespace SCT.Logic.Utils.Imports;

public class SocioRules : IRules<Socio>
{
	public Expression<Func<Socio, string>> ForUnique => (Socio source) => source.Rfc;
}
