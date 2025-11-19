using System;
using System.Collections.Generic;
using SCT.Common.Models;

namespace SCT.Common.Entities;

public class Camion
{
	public int CamionId { get; set; }
	public string Numero { get; set; }
	public string Placas { get; set; }
	public string ClaveVehicular { get; set; }
	public string Modelo { get; set; }
    public Estatus Estatus { get; set; }
	public DateTime CreatedOn { get; set; }
	public DateTime? SuspendedOn { get; set; }
	public string TokenCreate { get; set; }
	public string LastTokenUpdate { get; set; }
	public Session Creator { get; set; }
	public Session LastUpdater { get; set; }
	public List<Socio> Socios { get; set; }
	public IList<SocioCamion> SociosCamiones { get; set; }
    public IList<PermisoCamion> PermisosCamiones { get; set; }
}
