using System;
using System.Linq;
using SCT.Common.Entities;
using SCT.Common.Models;

namespace SCT.Common.Mappings;

public static class MappingsExtension
{
	public static Employee Map(this EmployeeModel me)
	{
		return new Employee
		{
			EmployeeId = me.EmployeeId,
			Firstname = me.Firstname,
			LastnameF = me.LastnameF,
			LastnameM = me.LastnameM,
			Mobile = me.Mobile,
			Phone = me.Phone,
			User = me.User.Map(),
			UserId = me.UserId
		};
	}

	public static Employee Map(this NewEmployeeModel me)
	{
		return new Employee
		{
			Firstname = me.Firstname,
			LastnameF = me.LastnameF,
			LastnameM = me.LastnameM,
			Mobile = me.Mobile,
			Phone = me.Phone,
			User = new User
			{
				Email = me.Email
			}
		};
	}

	public static User Map(this UserModel me)
	{
		return new User
		{
			CreatedOn = me.CreateOn,
			Email = me.Email,
			LastLogin = me.LastLogin,
			Status = me.Status,
			SuspendedOn = me.SuspendedOn,
			UserId = me.UserId
		};
	}

	public static Permiso Map(this RegistraPermisoModel me)
	{
		return new Permiso
		{
			Numero = me.Numero,
			CreatedOn = DateTime.Now,
			Estatus = Estatus.Activa
		};
	}

	public static Permiso Map(this ActualizaPermisoModel me)
	{
		return new Permiso
		{
			Numero = me.Numero,
			PermisoId = me.PermisoId,
			Estatus = me.Estatus,
			CreatedOn = me.CreatedOn,
			SuspendedOn = me.SuspendedOn
		};
	}

	public static Camion Map(this RegistraCamionModel me)
	{
		return new Camion
		{
			Numero = me.Numero,
			ClaveVehicular = me.ClaveVehicular,
			Placas = me.Placas,
            Modelo = me.Modelo,
			Estatus = Estatus.Activa,
			CreatedOn = DateTime.Now
		};
	}

    public static Camion Map(this ActualizaCamionModel me)
	{
		return new Camion
		{
			CamionId = me.CamionId,
			Numero = me.Numero,
			ClaveVehicular = me.ClaveVehicular,
			Placas = me.Placas,
            Modelo = me.Modelo,
			CreatedOn = me.CreatedOn,
			Estatus = me.Estatus
		};
	}

    public static Banco Map(this RegistrarBancoModel me)
    {
        return new Banco
        {
            Nombre = me.Nombre,
            Cuenta = me.Cuenta,
            Estatus = Estatus.Activa,
            CreatedOn = DateTime.Now
        };
    }

    public static Banco Map(this ActualizaBancoModel me)
    {
        return new Banco
        {
            BancoId= me.BancoId,
            Nombre = me.Nombre,
            Cuenta = me.Cuenta,
            CreatedOn = me.CreatedOn,
            Estatus = me.Estatus
        };
    }

    public static Socio Map(this RegistraSocioModel me)
	{
		me.AMaterno = me.AMaterno ?? string.Empty;
		me.NoInterior = me.NoInterior ?? string.Empty;
        me.RazonSocial = string.IsNullOrEmpty(me.RazonSocial) ? $"{me.Nombre.Trim()} {me.APaterno.Trim()} {me.AMaterno.Trim()}" : me.RazonSocial;
        return new Socio
		{
			AMaterno = me.AMaterno,
			APaterno = me.APaterno,
			Calle = me.Calle,
			Ciudad = me.Ciudad,
			Colonia = me.Colonia,
			Cp = me.Cp,
			CreatedOn = DateTime.Now,
			CuentaContable = me.CuentaContable,
            Curp = me.Curp,
			EMail = me.EMail,
			Estado = me.Estado,
			Estatus = Estatus.Activa,
			Movil = me.Movil,
			NoExterior = me.NoExterior,
			NoInterior = me.NoInterior,
			RegimenFiscal = me.RegimenFiscal,
			Nombre = me.Nombre,
			Pais = me.Pais,
			RazonSocial = me.RazonSocial,
			Rfc = me.Rfc,
			Telefono = me.Telefono,
			FechaNacimiento = me.FechaNacimiento
		};
	}

	public static Socio Map(this ActualizaSocioModel me)
	{
		me.AMaterno = me.AMaterno ?? string.Empty;
		me.NoInterior = me.NoInterior ?? string.Empty;
        me.RazonSocial = string.IsNullOrEmpty(me.RazonSocial) ? $"{me.Nombre.Trim()} {me.APaterno.Trim()} {me.AMaterno.Trim()}" : me.RazonSocial;
		return new Socio
		{
			AMaterno = me.AMaterno,
			APaterno = me.APaterno,
			Calle = me.Calle,
			Ciudad = me.Ciudad,
			Colonia = me.Colonia,
			Cp = me.Cp,
			CreatedOn = me.CreatedOn,
			CuentaContable = me.CuentaContable,
            Curp = me.Curp,
			EMail = me.EMail,
			Estado = me.Estado,
			Estatus = me.Estatus,
			Movil = me.Movil,
			NoExterior = me.NoExterior,
			RegimenFiscal = me.RegimenFiscal,
			NoInterior = me.NoInterior,
			Nombre = me.Nombre,
			Pais = me.Pais,
			RazonSocial = me.RazonSocial,
			Rfc = me.Rfc,
			Telefono = me.Telefono,
			SocioId = me.SocioId,
			SuspendedOn = me.SuspendedOn,
			FechaNacimiento = me.FechaNacimiento
		};
	}

	public static Cliente Map(this RegistraClienteModel me)
	{
		me.NoInterior = me.NoInterior ?? string.Empty;
		return new Cliente
		{
			Calle = me.Calle,
			Ciudad = me.Ciudad,
			Colonia = me.Colonia,
			Cp = me.Cp,
			CuentaContable = me.CuentaContable,
			EMail = me.EMail,
			Atencion = me.Atencion,
			Estado = me.Estado,
			Movil = me.Movil,
			RegimenFiscal = me.RegimenFiscal,
			NoExterior = me.NoExterior,
			NoInterior = me.NoInterior,
			Pais = me.Pais,
			RazonSocial = me.RazonSocial,
			Rfc = me.Rfc,
			Telefono = me.Telefono
		};
	}

	public static Cliente Map(this ActualizaClienteModel me)
	{
		me.NoInterior = me.NoInterior ?? string.Empty;
		return new Cliente
		{
			ClienteId = me.ClienteId,
			RazonSocial = me.RazonSocial,
			Rfc = me.Rfc,
			CuentaContable = me.CuentaContable,
			Telefono = me.Telefono,
			Movil = me.Movil,
			EMail = me.EMail,
			Atencion = me.Atencion,
			Calle = me.Calle,
			NoExterior = me.NoExterior,
			NoInterior = me.NoInterior,
			RegimenFiscal = me.RegimenFiscal,
			Cp = me.Cp,
			Colonia = me.Colonia,
			Ciudad = me.Ciudad,
			Estado = me.Estado,
			Pais = me.Pais,
			Estatus = me.Estatus,
			CreatedOn = me.CreatedOn,
			SuspendedOn = me.SuspendedOn,
			LastTokenUpdate = me.LastTokenUpdate,
			LastUpdateOn = me.LastUpdateOn,
			TokenCreate = me.TokenCreate
		};
	}

	public static ContrareciboViaje Map(this RegistrarContraReciboViajeRequest model)
	{
		return new ContrareciboViaje
		{
			SocioId = model.SocioId,
			Socio = new Socio
			{
				Rfc = model.SocioRFC
			},
			ClienteId = model.ClienteId,
			Cliente = new Cliente
			{
				Rfc = model.ClienteRFC
			},
			Descripcion = model.Descripcion,
			Cantidad = model.Saldo.Cantidad,
			PrecioUnidad = model.Saldo.PrecioUnidad,
			SubTotal = model.Saldo.SubTotal,
			ImpuestosRetenidos = model.Saldo.ImpuestosRetenidos,
			ImpuestosTrasladados = model.Saldo.ImpuestosTrasladados,
			Total = model.Saldo.Total,
			Detalle = model.Detalle.Select((RegistrarContraReciboViajeRequest.RegistrarContraReciboViajeRequest_Detalle det) => new ContrareciboViajeDetalle
			{
				CamionId = det.CamionId,
				Camion = new Camion
				{
					Numero = det.NumeroCamion,
                    Placas = det.PlacasCamion
				},
                ClienteId = model.ClienteId,
                Cliente = new Cliente
                {
                    Rfc = model.ClienteRFC
                },
                PermisoId = det.PermisoId,
				Permiso = new Permiso
				{
					Numero = det.NumeroPermiso
				},
                SocioId = model.SocioId,
                Socio = new Socio
                {
                    Rfc = model.SocioRFC
                },
                
                Referencia = det.Referencia,
				Descripcion = det.Descripcion,
				Cantidad = det.Saldo.Cantidad,
				PrecioUnidad = det.Saldo.PrecioUnidad,
				SubTotal = det.Saldo.SubTotal, 
                ImpuestosRetenidos = det.Saldo.ImpuestosRetenidos,
                ImpuestosTrasladados = det.Saldo.ImpuestosTrasladados, 
                Total = det.Saldo.Total, 
            }).ToArray()
		};
	}

	public static RegistrarContraReciboViajeResponse MapToResponse(this ContrareciboViaje entity)
	{
		return new RegistrarContraReciboViajeResponse
		{
			Folio = entity.Folio,
			Serie = entity.Serie,
			Cantidad = entity.Cantidad,
			ImpuestosRetenidos = entity.ImpuestosRetenidos,
			ImpuestosTrasladados = entity.ImpuestosTrasladados,
			SubTotal = entity.SubTotal,
			Total = entity.Total
		};
	}

    public static ContrareciboViaje Map(this EditarContraReciboViajeRequest model)
    {
        return new ContrareciboViaje
        {
            SocioId = model.SocioId,
            Socio = new Socio
            {
                Rfc = model.SocioRFC
            },
            ClienteId = model.ClienteId,
            Cliente = new Cliente
            {
                Rfc = model.ClienteRFC
            },
            ContrareciboViajeId = model.ContrareciboId,
            Descripcion = model.Descripcion,
            Folio = model.Folio,
            Serie = model.Serie,
            Cantidad = model.Saldo.Cantidad,
            PrecioUnidad = model.Saldo.PrecioUnidad,
            SubTotal = model.Saldo.SubTotal,
            ImpuestosRetenidos = model.Saldo.ImpuestosRetenidos,
            ImpuestosTrasladados = model.Saldo.ImpuestosTrasladados,
            Total = model.Saldo.Total,
            Detalle = model.Detalle.Select(det => new ContrareciboViajeDetalle
            {
                CamionId = det.CamionId,
                Camion = new Camion
                {
                    Numero = det.NumeroCamion,
                    Placas = det.PlacasCamion
                },
                ClienteId = model.ClienteId,
                Cliente = new Cliente
                {
                    Rfc = model.ClienteRFC
                },
                PermisoId = det.PermisoId,
                Permiso = new Permiso
                {
                    Numero = det.NumeroPermiso
                },
                SocioId = model.SocioId,
                Socio = new Socio
                {
                    Rfc = model.SocioRFC
                },
                ContrareciboViajeId = model.ContrareciboId,
                ContrareciboViajeDetalleId = det.ContrareciboDetalleId,
                Referencia = det.Referencia,
                Descripcion = det.Descripcion,
                Cantidad = det.Saldo.Cantidad,
                PrecioUnidad = det.Saldo.PrecioUnidad,
                SubTotal = det.Saldo.SubTotal,
                ImpuestosRetenidos = det.Saldo.ImpuestosRetenidos,
                ImpuestosTrasladados = det.Saldo.ImpuestosTrasladados,
                Total = det.Saldo.Total,
                Estatus = det.Estatus,
                Token = det.EstaSucio ? "X" : String.Empty
            }).ToArray()
        };
    }

    public static OrdenTrabajo Map(this RegistrarOrdenTrabajoRequest model)
	{
		return new OrdenTrabajo
		{
			ClienteId = model.ClienteId,
			ImpuestosRetenidos = model.ImpuestosRetenidos,
			ImpuestosTrasladados = model.ImpuestosTrasladados,
			SubTotal = model.SubTotal,
			Total = model.Total,
			Detalle = model.Detalle.Select((RegistrarOrdenTrabajoRequest.RegistrarOrdenTrabajoDetalleRequest det) => new OrdenTrabajoDetalle
			{
				ContrareciboViajeId = det.ContrareciboViajeId,
				ContrareciboViajeDetalleId = det.ContrareciboViajeDetalleId
			}).ToArray()
		};
	}

	public static RegistrarOrdenTrabajoResponse MapToResponse(this OrdenTrabajo entity)
	{
		return new RegistrarOrdenTrabajoResponse
		{
			Folio = entity.Folio,
			Serie = entity.Serie,
			ImpuestosRetenidos = entity.ImpuestosRetenidos,
			ImpuestosTrasladados = entity.ImpuestosTrasladados,
			SubTotal = entity.SubTotal,
			Total = entity.Total
		};
	}
}
