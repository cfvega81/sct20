using System;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Logic;

public static class CuotaLogicExtensions
{
	public static CuotaPagada ToCuotaPagada(this CuotaPorPagarModel cuotaPorPagar)
	{
		return new CuotaPagada
		{
			Descuento = cuotaPorPagar.Descuento,
			CuotaId = cuotaPorPagar.CuotaId,
			Importe = cuotaPorPagar.PorPagar + cuotaPorPagar.Descuento,
			Estatus = CuotaPagadaEstatus.Pagada,
			Total = cuotaPorPagar.PorPagar
		};
	}

	public static CuotaPagadaCancelada ToCuotaPagadaCancelada(this CuotaPagada cuotaPagada, DimensionFecha dimensionFecha, DateTime fecha, string token, string motivo)
	{
		return new CuotaPagadaCancelada
		{
			CuotaPagadaId = cuotaPagada.CuotaPagadaId,
			CuotaId = cuotaPagada.CuotaId,
			FechaCancelacionId = dimensionFecha.DimensionFechaId,
			HoraCancelacion = fecha.TimeOfDay,
			Importe = cuotaPagada.Importe,
			Descuento = cuotaPagada.Descuento,
			Total = cuotaPagada.Total,
			Token = token,
			Motivo = motivo
		};
	}

	public static Caja ToCajaIngresada(this CuotaPorPagarModel cuotaPorPagar, DimensionFecha dimensionFecha, DateTime fecha, string token, string concepto)
	{
		return new Caja
		{
			FechaRegistroId = dimensionFecha.DimensionFechaId,
			HoraRegistro = fecha.TimeOfDay,
			Token = token,
			Importe = cuotaPorPagar.PorPagar,
			Concepto = concepto
		};
	}

	public static Caja ToCajaEgresada(this CuotaPagadaCancelada cuotaPagadaCancelada, DimensionFecha dimensionFecha, DateTime fecha, string token, string concepto)
	{
		return new Caja
		{
			FechaRegistroId = dimensionFecha.DimensionFechaId,
			HoraRegistro = fecha.TimeOfDay,
			Token = token,
			Importe = -Math.Abs(cuotaPagadaCancelada.Importe),
			Concepto = concepto
		};
	}

	public static CuotaCancelada ToCuotaCancelada(this CuotaPagadaCancelada cuotaPagadaCancelada, DimensionFecha dimensionFecha, DateTime fecha, string token, int authId, string concepto)
	{
		return new CuotaCancelada
		{
			CuotaId = cuotaPagadaCancelada.CuotaId,
			FechaCancelacionId = dimensionFecha.DimensionFechaId,
			HoraCancelacion = fecha.TimeOfDay,
			Token = token,
			AuthorizationId = authId,
			Motivo = concepto
		};
	}

	public static CuotaCancelada ToCuotaCancelada(this CuotaPorCancelarModel cuotaPorCancelarModel, DimensionFecha dimensionFecha, DateTime fecha, string token, int authId)
	{
		return new CuotaCancelada
		{
			CuotaId = cuotaPorCancelarModel.CuotaId,
			FechaCancelacionId = dimensionFecha.DimensionFechaId,
			HoraCancelacion = fecha.TimeOfDay,
			Token = token,
			AuthorizationId = authId,
			Motivo = cuotaPorCancelarModel.Motivo
		};
	}
}
