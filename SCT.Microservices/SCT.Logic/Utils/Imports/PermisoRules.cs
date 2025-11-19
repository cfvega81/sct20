using System;
using System.Linq.Expressions;
using SCT.Common.Entities;

namespace SCT.Logic.Utils.Imports;

public class PermisoRules : IRules<Permiso>
{
	public Expression<Func<Permiso, string>> ForUnique => (Permiso info) => info.Numero;
}
