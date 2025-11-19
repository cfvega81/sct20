using System.Text.RegularExpressions;

namespace SCT.Common.Utils;

public static class Moneda
{
	private static string[] UNIDADES = new string[10] { "", "un ", "dos ", "tres ", "cuatro ", "cinco ", "seis ", "siete ", "ocho ", "nueve " };

	private static string[] DECENAS = new string[18]
	{
		"diez ", "once ", "doce ", "trece ", "catorce ", "quince ", "dieciseis ", "diecisiete ", "dieciocho ", "diecinueve",
		"veinte ", "treinta ", "cuarenta ", "cincuenta ", "sesenta ", "setenta ", "ochenta ", "noventa "
	};

	private static string[] CENTENAS = new string[10] { "", "ciento ", "doscientos ", "trecientos ", "cuatrocientos ", "quinientos ", "seiscientos ", "setecientos ", "ochocientos ", "novecientos " };

	private static Regex r;

	public static string Convertir(this decimal valor, bool mayusculas, string moneda = "PESOS")
	{
		string numero = valor.ToString();
		string literal = "";
		numero = numero.Replace(".", ",");
		if (numero.IndexOf(",") == -1)
		{
			numero += ",00";
		}
		r = new Regex("\\d{1,9},\\d{1,2}");
		MatchCollection mc = r.Matches(numero);
		if (mc.Count > 0)
		{
			string[] Num = numero.Split(',');
			string MN = " M.N.";
			if (moneda != "PESOS")
			{
				MN = "";
			}
			string parte_decimal = moneda + " " + Num[1] + "/100" + MN;
			literal = ((int.Parse(Num[0]) == 0) ? "cero " : ((int.Parse(Num[0]) > 999999) ? getMillones(Num[0]) : ((int.Parse(Num[0]) > 999) ? getMiles(Num[0]) : ((int.Parse(Num[0]) > 99) ? getCentenas(Num[0]) : ((int.Parse(Num[0]) <= 9) ? getUnidades(Num[0]) : getDecenas(Num[0]))))));
			if (mayusculas)
			{
				return (literal + parte_decimal).ToUpper();
			}
			return literal + parte_decimal;
		}
		return literal = null;
	}

	private static string getUnidades(string numero)
	{
		string num = numero.Substring(numero.Length - 1);
		return UNIDADES[int.Parse(num)];
	}

	private static string getDecenas(string num)
	{
		int i = int.Parse(num);
		if (i < 10)
		{
			return getUnidades(num);
		}
		if (i > 19)
		{
			string u = getUnidades(num);
			if (u.Equals(""))
			{
				return DECENAS[int.Parse(num.Substring(0, 1)) + 8];
			}
			return DECENAS[int.Parse(num.Substring(0, 1)) + 8] + "y " + u;
		}
		return DECENAS[i - 10];
	}

	private static string getCentenas(string num)
	{
		if (int.Parse(num) > 99)
		{
			if (int.Parse(num) == 100)
			{
				return " cien ";
			}
			return CENTENAS[int.Parse(num.Substring(0, 1))] + getDecenas(num.Substring(1));
		}
		return getDecenas(int.Parse(num).ToString() ?? "");
	}

	private static string getMiles(string numero)
	{
		string c = numero.Substring(numero.Length - 3);
		string i = numero.Substring(0, numero.Length - 3);
		string j = "";
		if (int.Parse(i) > 0)
		{
			j = getCentenas(i);
			return j + "mil " + getCentenas(c);
		}
		return getCentenas(c) ?? "";
	}

	private static string getMillones(string numero)
	{
		string miles = numero.Substring(numero.Length - 6);
		string millon = numero.Substring(0, numero.Length - 6);
		string i = "";
		i = ((millon.Length <= 1) ? (getUnidades(millon) + "millon ") : (getCentenas(millon) + "millones "));
		return i + getMiles(miles);
	}
}
