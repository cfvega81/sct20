using System.Collections.Generic;

namespace SCT.Common.Entities;

public class Route
{
	public int RouteId { get; set; }

	public string Path { get; set; }

	public string Category { get; set; }

	public string Action { get; set; }

	public string Description { get; set; }

	public List<User> Users { get; set; }

	public List<Rol> Roles { get; set; }

	public IList<UserRoute> UsersRoutes { get; set; }

	public IList<RouteRol> RoutesRoles { get; set; }
}
