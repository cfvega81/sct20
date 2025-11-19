using System.Collections.Generic;

namespace SCT.Common.Entities;

public class Access
{
	public int AccessId { get; set; }

	public string Name { get; set; }

	public string Description { get; set; }

	public List<User> Users { get; set; }

	public List<Rol> Roles { get; set; }

	public IList<AccessRol> AccessesRoles { get; set; }

	public IList<AccessUser> AccessesUsers { get; set; }
}
