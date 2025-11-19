using System;
using System.Collections.Generic;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Socio
{
	public int SocioId { get; set; }
	public string Nombre { get; set; }
	public string APaterno { get; set; }
	public string AMaterno { get; set; }
	public string RazonSocial { get; set; }
	public string RegimenFiscal { get; set; }
	public string Rfc { get; set; }
	public string Curp { get; set; }
    public string CuentaContable { get; set; }
	public string Telefono { get; set; }
	public string Movil { get; set; }
	public string EMail { get; set; }
	public string Calle { get; set; }
	public string NoExterior { get; set; }
	public string NoInterior { get; set; }
	public string Cp { get; set; }
	public string Colonia { get; set; }
	public string Localidad { get; set; }
	public string Ciudad { get; set; }
    public string Estado { get; set; }
	public string Pais { get; set; }
	public DateTime FechaNacimiento { get; set; }
	public Estatus Estatus { get; set; }
	public DateTime CreatedOn { get; set; }
	public string TokenCreate { get; set; }
	public DateTime? SuspendedOn { get; set; }
	public string LastTokenUpdate { get; set; }
	public Session Creator { get; set; }
	public Session LastUpdater { get; set; }

    public ICollection<SocioTarea> Tareas { get; set; }
	public ICollection<Camion> Camiones { get; set; }
	public ICollection<Permiso> Permisos { get; set; }
	public ICollection<SocioPermiso> SociosPermisos { get; set; }
	public ICollection<SocioCamion> SociosCamiones { get; set; }
}
