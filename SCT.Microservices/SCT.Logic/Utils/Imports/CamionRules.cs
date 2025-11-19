using System;
using System.Linq.Expressions;
using SCT.Common.Entities;

namespace SCT.Logic.Utils.Imports;

public class CamionRules : IRules<Camion>
{
	public Expression<Func<Camion, string>> ForUnique => (Camion info) => info.Numero;
}
