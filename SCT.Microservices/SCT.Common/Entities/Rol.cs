using System.Collections.Generic;

namespace SCT.Common.Entities;

public class Rol
{
	public int RolId { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public List<User> Users { get; set; }

	public List<Route> Routes { get; set; }

	public List<Access> Accesses { get; set; }

	public IList<UserRol> UsersRoles { get; set; }

	public IList<RouteRol> RoutesRoles { get; set; }

	public IList<AccessRol> AccessesRoles { get; set; }
}
