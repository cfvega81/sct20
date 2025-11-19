using System;

namespace SCT.Common.Models;

public enum Estatus
{
	Activa = 1,
	Inactiva = 0
}

public enum RespuestaSiNo
{
    Si = 1,
    No = 0
}

public enum LiquidacionTipoMovimiento
{
    Deduccion = 0,
    Percepcion = 1
}

[Flags]
public enum LiquidacionChequeEstatus
{
    Cancelado = 0,
    Generado = 1,
    Entregado = 2
}

public enum LiquidacionPolizaTipo
{
    Cheque = 1,
    Transferencia = 2
}
