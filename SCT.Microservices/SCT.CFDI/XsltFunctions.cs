using System;

namespace SCT.CFDI;

public class XsltFunctions
{
	public decimal roundnumber(decimal valor, int precision)
	{
		return Math.Round(valor, precision);
	}
}
