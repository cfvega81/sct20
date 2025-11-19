namespace SCT.Common.Entities;

public class RouteRol
{
	public int RolId { get; set; }

	public int RouteId { get; set; }

	public Rol Rol { get; set; }

	public Route Route { get; set; }
}
